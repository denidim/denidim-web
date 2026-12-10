namespace DenidimWeb.Web.ViewModels.Administration.Account
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Web.ViewModels.Validation;

    using static DenidimWeb.Common.AccountRules;

    // What the form that changes the email the administrator signs in with takes. The messages
    // are the account's (AccountRules).
    public class ChangeEmailInputModel
    {
        [Required(ErrorMessage = EmailRequiredMessage)]
        [MaxLength(EmailMaxLength, ErrorMessage = EmailShapeMessage)]
        [StrictEmail(ErrorMessage = EmailShapeMessage)]
        public string NewEmail { get; set; }

        // The proof that the owner of the account is asking, and not someone at a browser left
        // signed in.
        [Required(ErrorMessage = PasswordRequiredMessage)]
        public string CurrentPassword { get; set; }
    }
}
