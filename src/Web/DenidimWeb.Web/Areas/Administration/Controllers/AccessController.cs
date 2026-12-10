namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.Services.Accounts;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Administration.Access;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;

    // The door of the admin panel: signing in and signing out. It has to open for someone who is
    // not signed in, so it is the one controller of the area on BaseController directly, and
    // not on AdministrationController. The actions are Login and Logout because Controller
    // already has methods named SignIn and SignOut.
    [Area(AdministrationController.AreaName)]
    [AllowAnonymous]
    public class AccessController : BaseController
    {
        // Carries a notice across the redirect to the sign-in page ("You've signed out.").
        private const string NoticeKey = "AccessNotice";

        private readonly IAdminAccountService accounts;

        public AccessController(IAdminAccountService accounts)
        {
            this.accounts = accounts;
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
        public async Task<IActionResult> Login([Bind(Prefix = nameof(LoginPageViewModel.Form))] LoginInputModel form, string returnUrl = null)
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
