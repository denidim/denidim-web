namespace DenidimWeb.Web.ViewModels.Administration.Access
{
    // Everything the page a reset link opens shows that is not written in the page itself.
    public class ResetPasswordPageViewModel
    {
        // The account and the code from the link. A password never comes back.
        public ResetPasswordInputModel Form { get; set; }

        // True when the link no longer works: too old, used already, or cut short. The page
        // then offers a new one in place of the form.
        public bool LinkRefused { get; set; }
    }
}
