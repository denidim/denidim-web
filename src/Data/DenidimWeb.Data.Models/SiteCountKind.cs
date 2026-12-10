namespace DenidimWeb.Data.Models
{
    // What the site counts of its visitors' doings (SiteCount). The numbers are what the
    // database keeps, so a kind keeps its number for good and a new kind takes the next one,
    // with a migration: the database checks that a number is one of these
    // (SiteCountConfiguration).
    public enum SiteCountKind
    {
        // Someone arrived from outside the site (a search, a link, the address typed in) and
        // scrolled, tapped, pressed a key or moved the mouse. The same person coming back is
        // counted again.
        VisitOnPhone = 0,

        VisitOnComputer = 1,

        // The free homepage concept form shown afresh.
        ConceptOpened = 2,

        // The contact form shown afresh.
        ContactOpened = 3,

        // A tap on our phone number, wherever it stands.
        CallTapped = 4,

        // A tap on our email address, wherever it stands.
        EmailTapped = 5,
    }
}
