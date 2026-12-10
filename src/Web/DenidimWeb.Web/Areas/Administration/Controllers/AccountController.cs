namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Web.Services.Accounts;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Administration.Account;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;

    // The administrator's own account: the password and the email they sign in with, changed
    // without a developer. Two forms on one page, each sent to an address of its own. Both ask
    // for the current password, so both are under the door's limit: without it, whoever finds a
    // browser left signed in could guess at the password here without the pause.
    public class AccountController : AdministrationController
    {
        // Carries a notice across the redirect back to the page ("Your password has been
        // changed.").
        private const string NoticeKey = "AccountNotice";

        private const string PasswordForm = nameof(AccountPageViewModel.Password);

        private const string EmailForm = nameof(AccountPageViewModel.Email);

        private readonly IAdminAccountService accounts;

        public AccountController(IAdminAccountService accounts)
        {
            this.accounts = accounts;
        }

        [HttpGet(AdminAddresses.Account)]
        public Task<IActionResult> Index()
        {
            return this.ShowAsync(new ChangePasswordInputModel(), new ChangeEmailInputModel());
        }

        [HttpPost(AdminAddresses.ChangePassword)]
        [EnableRateLimiting(RateLimits.AccountPolicy)]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = PasswordForm)] ChangePasswordInputModel form)
        {
            if (this.ModelState.IsValid)
            {
                IdentityResult result = await this.accounts.ChangePasswordAsync(this.User, form.CurrentPassword, form.NewPassword);
                if (result.Succeeded)
                {
                    this.TempData[NoticeKey] = AccountRules.PasswordChangedMessage;
                    return this.Redirect(AdminAddresses.Account);
                }

                this.AddRefusals(result, PasswordForm, nameof(ChangePasswordInputModel.NewPassword));
            }

            return await this.ShowAsync(form, new ChangeEmailInputModel());
        }

        [HttpPost(AdminAddresses.ChangeEmail)]
        [EnableRateLimiting(RateLimits.AccountPolicy)]
        public async Task<IActionResult> ChangeEmail([Bind(Prefix = EmailForm)] ChangeEmailInputModel form)
        {
            if (this.ModelState.IsValid)
            {
                IdentityResult result = await this.accounts.ChangeLoginEmailAsync(this.User, form.NewEmail, form.CurrentPassword);
                if (result.Succeeded)
                {
                    this.TempData[NoticeKey] = AccountRules.EmailChangedMessage(form.NewEmail);
                    return this.Redirect(AdminAddresses.Account);
                }

                this.AddRefusals(result, EmailForm, nameof(ChangeEmailInputModel.NewEmail));
            }

            return await this.ShowAsync(new ChangePasswordInputModel(), form);
        }

        // Each of Identity's refusals goes under the box it is about, in the form it came from. A
        // wrong current password is said in the site's own words. Any other refusal is about the
        // new value, and Identity's own sentence says which rule it broke.
        private void AddRefusals(IdentityResult result, string form, string newValueField)
        {
            foreach (IdentityError error in result.Errors)
            {
                if (error.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
                {
                    this.ModelState.AddModelError(form + "." + nameof(ChangePasswordInputModel.CurrentPassword), AccountRules.WrongCurrentPasswordMessage);
                }
                else
                {
                    this.ModelState.AddModelError(form + "." + newValueField, error.Description);
                }
            }
        }

        // A form comes back with what was typed, but never with a password: written into the
        // page, it would stand in its source and in the browser's copy of it.
        private async Task<IActionResult> ShowAsync(ChangePasswordInputModel password, ChangeEmailInputModel email)
        {
            password.CurrentPassword = null;
            password.NewPassword = null;
            password.ConfirmPassword = null;
            email.CurrentPassword = null;

            this.SetPageMeta("Account", description: null, canonical: null);

            return this.View(nameof(this.Index), new AccountPageViewModel
            {
                LoginEmail = await this.accounts.GetLoginEmailAsync(this.User),
                Notice = this.TempData[NoticeKey] as string,
                Password = password,
                Email = email,
            });
        }
    }
}
