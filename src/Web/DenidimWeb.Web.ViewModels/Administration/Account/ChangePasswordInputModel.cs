namespace DenidimWeb.Web.ViewModels.Administration.Account
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Common;

    using static DenidimWeb.Common.AccountRules;

    // What the form that changes the password takes. The messages are the account's
    // (AccountRules), and the shortest password is the one Identity counts by.
    public class ChangePasswordInputModel
    {
        [Required(ErrorMessage = PasswordRequiredMessage)]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = NewPasswordRequiredMessage)]
        [MinLength(GlobalConstants.PasswordMinimumLength, ErrorMessage = PasswordTooShortMessage)]
        public string NewPassword { get; set; }

        // Typed twice, so a slip of the finger does not lock the administrator out.
        [Required(ErrorMessage = PasswordAgainRequiredMessage)]
        [Compare(nameof(NewPassword), ErrorMessage = PasswordsDifferMessage)]
        public string ConfirmPassword { get; set; }
    }
}
