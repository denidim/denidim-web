namespace DenidimWeb.Web
{
    using System.Globalization;

    // Where the drawings on a service's page are kept. A step of the example on the page has a
    // line drawing beside its words. The words are in the database; a drawing is a picture
    // written as a view, so it is a file, found by the service's slug and the step's number:
    // Views/Services/Drawings/{slug}/_Step{number}.cshtml.
    //
    // A step with no such file is shown with its words alone.
    public static class ServiceDrawings
    {
        public static string ExampleStep(string slug, int number)
        {
            return "~/Views/Services/Drawings/" + slug + "/_Step" + number.ToString(CultureInfo.InvariantCulture) + ".cshtml";
        }
    }
}
