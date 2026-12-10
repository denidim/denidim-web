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

        // How long a link for a new password works. Program.cs gives the same number to
        // Identity, which is what enforces it; the pages and the email say it.
        public const int ResetLinkHours = 2;

        // The longest address the email standard allows. Identity's column holds 256, so a
        // longer one would fail in the database instead of under its box.
        public const int EmailMaxLength = 254;

        public const string EmailRequiredMessage = "Enter the email you sign in with.";

        public const string EmailShapeMessage = "Enter a full email address, for example name@example.com.";

        public const string PasswordRequiredMessage = "Enter your password.";

        public const string NewPasswordRequiredMessage = "Enter a new password.";

        // {1} is the shortest length, written in by the attribute that checks it ([MinLength]),
        // so the page says GlobalConstants.PasswordMinimumLength, the number Identity counts by.
        public const string PasswordTooShortMessage = "Use at least {1} characters.";

        public const string PasswordAgainRequiredMessage = "Type the new password again.";

        public const string PasswordsDifferMessage = "The two passwords are not the same.";

        public const string WrongCurrentPasswordMessage = "That is not your current password.";

        public const string PasswordChangedMessage = "Your password has been changed. Use the new one the next time you sign in.";

        public const string SignedOutMessage = "You've signed out.";

        // At the top of the sign-in page, after a new password was chosen through a link.
        public const string PasswordResetMessage = "Your password has been changed. Sign in with the new one.";

        // Under the box of a new password, wherever one is chosen.
        public static readonly string NewPasswordHint =
            $"At least {GlobalConstants.PasswordMinimumLength} characters. A few words in a row work well.";

        // Said after every sign-in that fails, whatever the reason: a wrong password, an address
        // that is not the login, a login that is paused. One sentence for all three tells a
        // stranger nothing about which address signs in, and tells the owner the rule they may
        // just have run into.
        public static readonly string SignInFailedMessage =
            $"That email and password don't match. After {WrongPasswordsBeforePause} wrong tries in a row, sign-in pauses for {PauseMinutes} minutes.";

        public static string EmailChangedMessage(string email)
        {
            return $"You now sign in as {email}. A forgotten password is reset through it too.";
        }
    }
}
