namespace DenidimWeb.Common
{
    // The rules of the administrator's account and every message its forms show, written once.
    // Identity's options (IdentityOptionsProvider) take the numbers from here, and the forms'
    // input models take the messages, so a page says the numbers Identity counts by.
    public static class AccountRules
    {
        // After this many wrong passwords in a row the login pauses, for this long.
        public const int WrongPasswordsBeforePause = 5;

        public const int PauseMinutes = 5;

        public const string EmailRequiredMessage = "Enter the email you sign in with.";

        public const string EmailShapeMessage = "Enter a full email address, for example name@example.com.";

        public const string PasswordRequiredMessage = "Enter your password.";

        public const string SignedOutMessage = "You've signed out.";

        // Said after every sign-in that fails, whatever the reason: a wrong password, an address
        // that is not the login, a login that is paused. One sentence for all three tells a
        // stranger nothing about which address signs in, and tells the owner the rule they may
        // just have run into.
        public static readonly string SignInFailedMessage =
            $"That email and password don't match. After {WrongPasswordsBeforePause} wrong tries in a row, sign-in pauses for {PauseMinutes} minutes.";
    }
}
