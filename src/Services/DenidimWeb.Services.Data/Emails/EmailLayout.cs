namespace DenidimWeb.Services.Data.Emails
{
    using System.Text;

    using DenidimWeb.Common;

    // The parts every email of the site is put together from, written once: the page around it,
    // a paragraph, a list of rows and a link. They are plain on purpose: no picture, and the
    // styles written into each tag, which is what mail programs read. Each part takes HTML that
    // is ready: whatever was typed is encoded (EmailText) before it reaches them.
    public static class EmailLayout
    {
        // The name an email from the site itself shows in an inbox, so that it stands apart from
        // the emails people write to the business.
        public const string WebsiteFromName = GlobalConstants.SystemName + " website";

        public static string Document(string body)
        {
            return "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"></head>"
                + "<body style=\"font-family: Arial, Helvetica, sans-serif; font-size: 15px; line-height: 1.5; color: #1a1a1a;\">"
                + body
                + "</body></html>";
        }

        public static string Paragraph(string html)
        {
            return "<p style=\"margin: 0 0 16px;\">" + html + "</p>";
        }

        public static string Rows(StringBuilder rows)
        {
            return "<table cellpadding=\"0\" cellspacing=\"0\" style=\"margin: 0 0 16px; border-collapse: collapse;\">"
                + rows
                + "</table>";
        }

        public static string Row(string label, string html)
        {
            return "<tr><td style=\"padding: 4px 16px 4px 0; color: #555555; vertical-align: top;\">" + label + "</td>"
                + "<td style=\"padding: 4px 0; vertical-align: top;\">" + html + "</td></tr>";
        }

        public static string Link(string href, string html)
        {
            return $"<a href=\"{href}\">{html}</a>";
        }
    }
}
