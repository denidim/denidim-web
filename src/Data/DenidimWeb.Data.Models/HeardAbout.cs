namespace DenidimWeb.Data.Models
{
    // How a visitor answered "How did you hear about us?" on one of the forms. The numbers are
    // what the database keeps, so an answer keeps its number for good and a new answer takes the
    // next one, with a migration: the database checks that a number is one of these
    // (EnquiryConfiguration). The name of each is the word its choice on a form posts.
    public enum HeardAbout
    {
        // The visitor left the question alone.
        NotSaid = 0,

        GoogleSearch = 1,

        GoogleMaps = 2,

        Facebook = 3,

        Instagram = 4,

        LinkedIn = 5,

        Recommended = 6,

        // The line "Website by Denidim Web" on a customer's site.
        CustomerSite = 7,

        // Someone the business wrote to first, or showed an example site to.
        WeGotInTouch = 8,

        SomewhereElse = 9,
    }
}
