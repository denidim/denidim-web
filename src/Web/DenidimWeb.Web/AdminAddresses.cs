namespace DenidimWeb.Web
{
    using System.Collections.Generic;

    // The addresses of the admin panel that more than one place names, each written once: the
    // sign-in cookie's options, the panel's menu, its forms and the tests all take them from
    // here. The public pages' addresses are in SiteAddresses.
    public static class AdminAddresses
    {
        // What every address of the panel starts with, and the dashboard's own address. An
        // answer under it is kept out of search engines (Program.cs).
        public const string Start = "/administration";

        // The door: where a browser that is not signed in is sent from any address of the
        // panel.
        public const string SignIn = Start + "/sign-in";

        // The button in the panel's menu sends a form here.
        public const string SignOut = Start + "/sign-out";

        // A forgotten password: the page that emails a link, and the page the link opens. Both
        // are part of the door, open to anyone.
        public const string ForgotPassword = Start + "/forgot-password";

        public const string ResetPassword = Start + "/reset-password";

        // The administrator's own account, and the two forms on its page: the password and the
        // email they sign in with.
        public const string Account = Start + "/account";

        public const string ChangePassword = Account + "/password";

        public const string ChangeEmail = Account + "/email";

        // The list of enquiries, the page of one, by its number, and the page that asks before
        // one is deleted, which its form is sent back to. A route is the pattern; a link is made
        // with Enquiry(id) or DeleteEnquiry(id).
        public const string Enquiries = Start + "/enquiries";

        public const string EnquiryPattern = Enquiries + "/{id:int}";

        public const string DeleteEnquiryPattern = EnquiryPattern + "/delete";

        // The list of reviews, shown and hidden, the form of a new one, and the form of one that
        // is there, by its number, which is its page. The buttons of the list that show a review
        // and hide it send a form each to an address of its own, and the page that asks before
        // one is deleted is sent back to its own. A route is the pattern; a link is made with
        // Review(id), ShowReview(id), HideReview(id) or DeleteReview(id).
        public const string Reviews = Start + "/reviews";

        public const string NewReview = Reviews + "/new";

        public const string ReviewPattern = Reviews + "/{id:int}";

        public const string ShowReviewPattern = ReviewPattern + "/show";

        public const string HideReviewPattern = ReviewPattern + "/hide";

        public const string DeleteReviewPattern = ReviewPattern + "/delete";

        // The dashboard's two tables each show the last 30 days, unless the address names the
        // other period for it: ?visits=all for what visitors did, ?heard=all for how people heard
        // about us. A link is made with Dashboard(...), which keeps the other table's period.
        public const string VisitsPeriod = "visits";

        public const string HeardAboutPeriod = "heard";

        public const string SinceCountBegan = "all";

        // Where each table stands on the dashboard, so that a link to it lands on it.
        public const string VisitorsTable = "visitors";

        public const string HeardAboutTable = "heard-about";

        // The button under the table of what visitors did: whether this browser's looks at the
        // public site, once signed out, are counted.
        public const string CountThisBrowser = Start + "/count-this-browser";

        public const string DontCountThisBrowser = Start + "/dont-count-this-browser";

        public static string Dashboard(bool visitsSinceCountBegan, bool heardAboutSinceCountBegan, string table)
        {
            var query = new List<string>();
            if (visitsSinceCountBegan)
            {
                query.Add(VisitsPeriod + "=" + SinceCountBegan);
            }

            if (heardAboutSinceCountBegan)
            {
                query.Add(HeardAboutPeriod + "=" + SinceCountBegan);
            }

            return Start + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty) + "#" + table;
        }

        public static string Enquiry(int id)
        {
            return Enquiries + "/" + id;
        }

        public static string DeleteEnquiry(int id)
        {
            return Enquiry(id) + "/delete";
        }

        public static string Review(int id)
        {
            return Reviews + "/" + id;
        }

        public static string ShowReview(int id)
        {
            return Review(id) + "/show";
        }

        public static string HideReview(int id)
        {
            return Review(id) + "/hide";
        }

        public static string DeleteReview(int id)
        {
            return Review(id) + "/delete";
        }
    }
}
