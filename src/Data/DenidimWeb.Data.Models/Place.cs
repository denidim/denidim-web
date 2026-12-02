namespace DenidimWeb.Data.Models
{
    // A county or a town the business works in, and the page written for it.
    //
    // Places are not kept in a tree: a county and a town stand side by side, as their addresses
    // do, so nothing has to say which town lies in which county.
    public class Place : SitePage
    {
    }
}
