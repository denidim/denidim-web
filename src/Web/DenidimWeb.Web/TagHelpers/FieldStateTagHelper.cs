namespace DenidimWeb.Web.TagHelpers
{
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.AspNetCore.Razor.TagHelpers;

    // Ties each field of a form to the message under it, for a screen reader: the message gets
    // an id, the field names it in aria-describedby, and a field the server found wrong is
    // marked aria-invalid. ASP.NET's own tag helpers write neither, and written by hand in each
    // view they would be one more thing to forget. forms.js keeps them right in the browser.
    [HtmlTargetElement("input", Attributes = "asp-for")]
    [HtmlTargetElement("select", Attributes = "asp-for")]
    [HtmlTargetElement("textarea", Attributes = "asp-for")]
    [HtmlTargetElement("span", Attributes = "asp-validation-for")]
    public class FieldStateTagHelper : TagHelper
    {
        // The message's id is the field's id with this after it.
        public const string MessageIdEnding = "-error";

        // After ASP.NET's tag helpers, which write the name of the field and of its message.
        public override int Order => 1000;

        [HtmlAttributeNotBound]
        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (output.Attributes.TryGetAttribute("data-valmsg-for", out TagHelperAttribute messageFor))
            {
                output.Attributes.SetAttribute("id", MessageIdOf(messageFor.Value?.ToString()));
                return;
            }

            if (!output.Attributes.TryGetAttribute("name", out TagHelperAttribute name))
            {
                return;
            }

            var field = name.Value?.ToString();
            var describedBy = output.Attributes.TryGetAttribute("aria-describedby", out TagHelperAttribute given)
                ? given.Value + " " + MessageIdOf(field)
                : MessageIdOf(field);
            output.Attributes.SetAttribute("aria-describedby", describedBy);

            if (this.ViewContext.ViewData.ModelState.TryGetValue(field, out ModelStateEntry entry) && entry.Errors.Count > 0)
            {
                output.Attributes.SetAttribute("aria-invalid", "true");
            }
        }

        private static string MessageIdOf(string field)
        {
            return TagBuilder.CreateSanitizedId(field, "_") + MessageIdEnding;
        }
    }
}
