namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;

    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // What the full-stack tests of a form need, the same for every form: send it as a browser
    // does, read the page that comes back as a person reads it, find a field and its message,
    // and count what was saved.
    internal static class FormPages
    {
        // The form's hidden fields (the antiforgery token and the stamp among them) as a browser
        // sends them back, with the given fields on top.
        public static Task<HttpResponseMessage> PostAsync(HttpClient client, string address, Dictionary<string, string> fields)
        {
            return PostAsync(client, address, address, fields);
        }

        // The same, for a form that stands on one page and is sent to another address: the
        // button that signs out, in the admin panel's menu.
        public static async Task<HttpResponseMessage> PostAsync(HttpClient client, string page, string address, Dictionary<string, string> fields)
        {
            Dictionary<string, string> form = HiddenFieldsOf(await (await client.GetAsync(page)).Content.ReadAsStringAsync());
            Assert.Contains("__RequestVerificationToken", form.Keys);
            foreach (KeyValuePair<string, string> field in fields)
            {
                form[field.Key] = field.Value;
            }

            return await client.PostAsync(address, new FormUrlEncodedContent(form));
        }

        // The page as a person reads it: Razor writes an apostrophe and some signs by their
        // numbers.
        public static async Task<string> PageOf(HttpResponseMessage response)
        {
            return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        }

        public static string FieldOf(string page, string id)
        {
            return Regex.Match(page, "<(input|select|textarea)[^>]*\\sid=\"" + id + "\"[^>]*>").Value;
        }

        // The field is marked wrong and names its message, and the message stands under it.
        public static void AssertWrong(string page, string id, string message)
        {
            var field = FieldOf(page, id);
            Assert.Contains("aria-invalid=\"true\"", field);
            Assert.Contains(id + "-error", field);
            Assert.Matches("id=\"" + id + "-error\"[^>]*>" + Regex.Escape(message) + "<", page);
        }

        public static int RowsFrom(SqliteWebApplicationFactory server, string email)
        {
            using IServiceScope scope = server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return database.Enquiries.Count(x => x.Email == email);
        }

        private static Dictionary<string, string> HiddenFieldsOf(string page)
        {
            var hidden = new Dictionary<string, string>();
            foreach (Match input in Regex.Matches(page, "<input[^>]*type=\"hidden\"[^>]*>"))
            {
                var name = Regex.Match(input.Value, "\\sname=\"([^\"]+)\"").Groups[1].Value;
                if (name.Length > 0)
                {
                    hidden[name] = WebUtility.HtmlDecode(Regex.Match(input.Value, "\\svalue=\"([^\"]*)\"").Groups[1].Value);
                }
            }

            return hidden;
        }
    }
}
