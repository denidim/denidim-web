namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.Services.Accounts;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Administration.Access;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;

    // The door of the admin panel: signing in and signing out, and a forgotten password. It has
    // to open for someone who is not signed in, so it is the one controller of the area on
    // BaseController directly, and not on AdministrationController. The actions are Login and
    // Logout because Controller already has methods named SignIn and SignOut.
    [Area(AdministrationController.AreaName)]
    [AllowAnonymous]
    public class AccessController : BaseController
    {
        // Carries a notice across the redirect to the sign-in page ("You've signed out.").
        private const string NoticeKey = "AccessNotice";

        // Carries across the redirect that a request for a new password was taken.
        private const string SentKey = "ForgotPasswordSent";

        private const string Form = nameof(LoginPageViewModel.Form);

        private readonly IAdminAccountService accounts;
        private readonly IFormGuard formGuard;

        public AccessController(IAdminAccountService accounts, IFormGuard formGuard)
        {
            this.accounts = accounts;
            this.formGuard = formGuard;
        }

        [HttpGet(AdminAddresses.SignIn)]
        public IActionResult Login(string returnUrl = null)
        {
            if (this.User.IsInRole(GlobalConstants.AdministratorRoleName))
            {
                return this.Redirect(AdminAddresses.Start);
            }

            return this.ShowLogin(new LoginInputModel(), returnUrl, problem: null);
        }

        // A form that is wrong comes back with a message under each field. One that is right
        // and does not sign in, for whatever reason, comes back with the one sentence of
        // AccountRules, the email as typed and the password box empty. One that signs in goes to
        // the address of the panel the browser first asked for, and to the dashboard when that
        // is not an address of this site: a link from elsewhere could otherwise send the
        // administrator on to a copy of this page.
        [HttpPost(AdminAddresses.SignIn)]
        [EnableRateLimiting(RateLimits.AccountPolicy)]
        public async Task<IActionResult> Login([Bind(Prefix = Form)] LoginInputModel form, string returnUrl = null)
        {
            if (!this.ModelState.IsValid)
            {
                return this.ShowLogin(form, returnUrl, problem: null);
            }

            if (!await this.accounts.SignInAsync(form.Email, form.Password, form.KeepSignedIn))
            {
                return this.ShowLogin(form, returnUrl, AccountRules.SignInFailedMessage);
            }

            return this.Redirect(this.Url.IsLocalUrl(returnUrl) ? returnUrl : AdminAddresses.Start);
        }

        [HttpPost(AdminAddresses.SignOut)]
        [EnableRateLimiting(RateLimits.AccountPolicy)]
        public async Task<IActionResult> Logout()
        {
            await this.accounts.SignOutAsync();
            this.TempData[NoticeKey] = AccountRules.SignedOutMessage;
            return this.Redirect(AdminAddresses.SignIn);
        }

        [HttpGet(AdminAddresses.ForgotPassword)]
        public IActionResult ForgotPassword()
        {
            return this.ShowForgotPassword(new ForgotPasswordInputModel(), problem: null);
        }

        // Answered in the order of the public forms: the input model, the form guard, the
        // service, the redirect. The page is as public as they are, and each request that passes
        // is an email. Whatever address was typed, the page says the same, so it tells a
        // stranger nothing about which address signs in. A program's request is answered as a
        // person's is, and no email goes.
        [HttpPost(AdminAddresses.ForgotPassword)]
        [EnableRateLimiting(RateLimits.AccountPolicy)]
        public async Task<IActionResult> ForgotPassword([Bind(Prefix = Form)] ForgotPasswordInputModel form)
        {
            if (!this.ModelState.IsValid)
            {
                return this.ShowForgotPassword(form, problem: null);
            }

            FormGuardResult guard = await this.formGuard.CheckAsync(this.HttpContext, FormNames.ForgotPassword);
            if (guard == FormGuardResult.ChallengeFailed)
            {
                return this.ShowForgotPassword(form, FormNames.ChallengeFailedMessage);
            }

            if (guard == FormGuardResult.Passed)
            {
                await this.accounts.SendPasswordResetLinkAsync(form.Email, this.ResetLink);
            }

            this.TempData[SentKey] = true;
            return this.Redirect(AdminAddresses.ForgotPassword);
        }

        // Where the link in the email leads. Opened without a link there is nothing here to do.
        // A link that no longer works says so at once, before a new password is typed twice.
        [HttpGet(AdminAddresses.ResetPassword)]
        public async Task<IActionResult> ResetPassword(string userId = null, string code = null)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
            {
                return this.NotFound();
            }

            var form = new ResetPasswordInputModel { UserId = userId, Code = code };
            return this.ShowResetPassword(form, linkRefused: !await this.accounts.IsResetLinkValidAsync(userId, code));
        }

        // A link that stopped working while the page was open gets the same page as one that
        // was refused on the way in. Any other refusal is about the new password, under its box.
        [HttpPost(AdminAddresses.ResetPassword)]
        [EnableRateLimiting(RateLimits.AccountPolicy)]
        public async Task<IActionResult> ResetPassword([Bind(Prefix = Form)] ResetPasswordInputModel form)
        {
            if (!this.ModelState.IsValid)
            {
                return this.ShowResetPassword(form, linkRefused: false);
            }

            IdentityResult result = await this.accounts.ResetPasswordAsync(form.UserId, form.Code, form.NewPassword);
            if (result.Succeeded)
            {
                this.TempData[NoticeKey] = AccountRules.PasswordResetMessage;
                return this.Redirect(AdminAddresses.SignIn);
            }

            var linkRefused = false;
            foreach (IdentityError error in result.Errors)
            {
                if (error.Code == nameof(IdentityErrorDescriber.InvalidToken))
                {
                    linkRefused = true;
                }
                else
                {
                    this.ModelState.AddModelError(Form + "." + nameof(ResetPasswordInputModel.NewPassword), error.Description);
                }
            }

            return this.ShowResetPassword(form, linkRefused);
        }

        // The link in the email: the address of the page above, with the account and the code.
        // Built from the address the request came to, so it works on a developer's machine too.
        // That leans on what Program.cs says of the server: only Caddy can reach the site. Caddy
        // has to answer for the site's own name and no other, or a request sent with another
        // name could make the email carry a link to a copy of this page somewhere else.
        private string ResetLink(string userId, string code)
        {
            return this.Url.Action(nameof(this.ResetPassword), null, new { userId, code }, this.Request.Scheme);
        }

        private IActionResult ShowForgotPassword(ForgotPasswordInputModel form, string problem)
        {
            this.SetPageMeta("Forgotten password", description: null, canonical: null);

            return this.View(nameof(this.ForgotPassword), new ForgotPasswordPageViewModel
            {
                Form = form,
                Problem = problem,
                Sent = this.TempData[SentKey] is true,
            });
        }

        // A password never comes back into the page.
        private IActionResult ShowResetPassword(ResetPasswordInputModel form, bool linkRefused)
        {
            form.NewPassword = null;
            form.ConfirmPassword = null;
            this.SetPageMeta("Choose a new password", description: null, canonical: null);

            return this.View(nameof(this.ResetPassword), new ResetPasswordPageViewModel
            {
                Form = form,
                LinkRefused = linkRefused,
            });
        }

        private IActionResult ShowLogin(LoginInputModel form, string returnUrl, string problem)
        {
            form.Password = null;
            this.SetPageMeta("Sign in", description: null, canonical: null);

            return this.View(nameof(this.Login), new LoginPageViewModel
            {
                Form = form,
                ReturnUrl = returnUrl,
                Problem = problem,
                Notice = this.TempData[NoticeKey] as string,
            });
        }
    }
}
