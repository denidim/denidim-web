namespace DenidimWeb.Web.ViewModels.Administration.Access
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Web.ViewModels.Validation;

    using static DenidimWeb.Common.AccountRules;

    // What the sign-in form takes. The messages are the account's (AccountRules).
    public class LoginInputModel
    {
        [Required(ErrorMessage = EmailRequiredMessage)]
        [StrictEmail(ErrorMessage = EmailShapeMessage)]
        public string Email { get; set; }

        [Required(ErrorMessage = PasswordRequiredMessage)]
        public string Password { get; set; }

        // Ticked, the sign-in outlasts the browser being closed.
        public bool KeepSignedIn { get; set; }
    }
}
