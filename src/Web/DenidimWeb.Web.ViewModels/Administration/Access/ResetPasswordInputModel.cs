namespace DenidimWeb.Web.ViewModels.Administration.Access
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Common;

    using static DenidimWeb.Common.AccountRules;

    // What the form the link opens takes: the account and the code the link carried, and the
    // new password, typed twice. The messages are the account's (AccountRules).
    public class ResetPasswordInputModel
    {
        // Carried from the link through the form. Not marked as required: a form sent without
        // them is a link that does not work, and gets that page, not a message under a box the
        // page does not show.
        public string UserId { get; set; }

        public string Code { get; set; }

        [Required(ErrorMessage = NewPasswordRequiredMessage)]
        [MinLength(GlobalConstants.PasswordMinimumLength, ErrorMessage = PasswordTooShortMessage)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = PasswordAgainRequiredMessage)]
        [Compare(nameof(NewPassword), ErrorMessage = PasswordsDifferMessage)]
        public string ConfirmPassword { get; set; }
    }
}
