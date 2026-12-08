namespace DenidimWeb.Web.ViewModels.Validation
{
    using System;
    using System.ComponentModel.DataAnnotations;

    // An email address with a domain that ends in a dot and letters. [EmailAddress] only asks
    // for an "@" with something either side, so "jane@gmail" would pass and the reply would
    // never arrive. The message is the form's own (EnquiryRules).
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class StrictEmailAttribute : RegularExpressionAttribute
    {
        public const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$";

        public StrictEmailAttribute()
            : base(EmailPattern)
        {
        }
    }
}
