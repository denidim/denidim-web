namespace DenidimWeb.Web.Services.Forms
{
    // The public forms the form guard looks after. Each name is used three times and has to be
    // the same each time: the form's view gives it to the _FormGuard partial, which hands it to
    // the Turnstile widget as its action; the controller gives it to the guard when the form
    // comes back; and Cloudflare repeats it when asked about the token. Letters, digits, hyphens
    // and underscores only: that is what Turnstile accepts as an action.
    public static class FormNames
    {
        public const string Contact = "contact";

        // The request for a free homepage concept.
        public const string Concept = "concept";

        // The admin panel's forgotten password: as public as the two above, and each request
        // that passes is an email.
        public const string ForgotPassword = "forgot-password";

        // What a person is told when the Turnstile check did not pass. It is said out loud,
        // because a person can fail it: a slow connection, a blocked widget.
        public const string ChallengeFailedMessage =
            "We could not confirm that you are a person and not a program. Please wait for the check above the button to finish, then send the form again.";
    }
}
