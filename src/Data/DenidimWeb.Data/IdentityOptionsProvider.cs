namespace DenidimWeb.Data
{
    using System;

    using DenidimWeb.Common;

    using Microsoft.AspNetCore.Identity;

    public static class IdentityOptionsProvider
    {
        public static void GetIdentityOptions(IdentityOptions options)
        {
            // Length is what makes a password hard to guess, so that is the one rule: a long
            // phrase passes, where "Aa1!aa" met every character rule and fell to a word list.
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = GlobalConstants.PasswordMinimumLength;

            // The pause after wrong passwords. Its numbers are AccountRules', because the sign-in
            // page tells the administrator both of them.
            options.Lockout.MaxFailedAccessAttempts = AccountRules.WrongPasswordsBeforePause;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(AccountRules.PauseMinutes);
            options.Lockout.AllowedForNewUsers = true;
        }
    }
}
