namespace DenidimWeb.Web.ViewModels.Administration.Account
{
    // Everything the account page shows that is not written in the page itself.
    public class AccountPageViewModel
    {
        // The email the administrator signs in with now.
        public string LoginEmail { get; set; }

        // What the last form did, at the top of the page, or null.
        public string Notice { get; set; }

        // What stands in each form: empty when the page opens, and when the other form was
        // sent. A form that comes back wrong keeps what was typed, but never a password.
        public ChangePasswordInputModel Password { get; set; }

        public ChangeEmailInputModel Email { get; set; }
    }
}
