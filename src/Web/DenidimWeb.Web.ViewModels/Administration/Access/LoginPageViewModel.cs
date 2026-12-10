namespace DenidimWeb.Web.ViewModels.Administration.Access
{
    // Everything the sign-in page shows that is not written in the page itself.
    public class LoginPageViewModel
    {
        // What stands in the fields: empty when the page opens, the email as typed when the
        // form comes back. The password never comes back.
        public LoginInputModel Form { get; set; }

        // The address of the panel the browser first asked for, carried through the form, or
        // null.
        public string ReturnUrl { get; set; }

        // Why a form that was filled in right did not sign in, said at its top, or null.
        public string Problem { get; set; }

        // What the last step did, at the top of the page ("You've signed out."), or null.
        public string Notice { get; set; }
    }
}
