namespace DenidimWeb.Services.Data.Business
{
    using System.Collections.Generic;

    public interface IBusinessRecord
    {
        // The business as a search engine reads it, for the home page.
        IReadOnlyDictionary<string, object> BuildOrganization();

        // The site, published by the business: the name a search engine shows above a result.
        IReadOnlyDictionary<string, object> BuildSite();
    }
}
