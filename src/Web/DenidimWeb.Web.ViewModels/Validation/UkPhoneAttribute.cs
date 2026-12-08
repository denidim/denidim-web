namespace DenidimWeb.Web.ViewModels.Validation
{
    using System;
    using System.ComponentModel.DataAnnotations;

    // A UK mobile (07...) or landline (01, 02, 03...), written the UK way or with +44, with
    // spaces or hyphens anywhere between the digits. [Phone] would accept any run of digits, so a
    // mistyped number would only be found out when someone tried to call it. The message is the
    // form's own (EnquiryRules).
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class UkPhoneAttribute : RegularExpressionAttribute
    {
        // After the leading 0 or +44: a mobile is 7 and nine more digits, a landline is 1, 2 or 3
        // and eight or nine more. "+44 (0)20..." and "0044..." are accepted too, as people write
        // them. [0-9], not \d: \d also matches other scripts' digits in .NET but not in a browser.
        public const string PhonePattern = @"^ *(?:(?:\+|00)44[ -]?(?:\(0\)[ -]?|0)?|0)(?:7(?:[ -]?[0-9]){9}|[123](?:[ -]?[0-9]){8,9}) *$";

        public UkPhoneAttribute()
            : base(PhonePattern)
        {
        }
    }
}
