namespace DenidimWeb.Web.ViewModels.Administration.Access
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Web.ViewModels.Validation;

    using static DenidimWeb.Common.AccountRules;

    // What the form for a forgotten password takes. The messages are the account's
    // (AccountRules).
    public class ForgotPasswordInputModel
    {
        [Required(ErrorMessage = EmailRequiredMessage)]
        [StrictEmail(ErrorMessage = EmailShapeMessage)]
        public string Email { get; set; }
    }
}
