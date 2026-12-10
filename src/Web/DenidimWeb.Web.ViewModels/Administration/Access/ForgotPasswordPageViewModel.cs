namespace DenidimWeb.Web.ViewModels.Administration.Access
{
    // Everything the page for a forgotten password shows that is not written in the page itself.
    public class ForgotPasswordPageViewModel
    {
        // What stands in the field: empty when the page opens, as typed when the form comes
        // back.
        public ForgotPasswordInputModel Form { get; set; }

        // Why a form that was filled in right was not taken, said at its top, or null.
        public string Problem { get; set; }

        // True once a request was taken: the page then says what happens next in place of the
        // form. The same for every address, so it says nothing about whether an email went.
        public bool Sent { get; set; }
    }
}
