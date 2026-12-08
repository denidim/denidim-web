namespace DenidimWeb.Web
{
    using System;

    // The two pictures of an example site: its first screen on a computer and on a phone. The
    // row of the example names the large file of each. The small file beside it and the sizes
    // of both are found here by a rule, so the database holds one path for each picture and
    // not four values that could disagree.
    //
    // Each picture is kept three times under wwwroot/img/work: taken at twice the size it is
    // drawn at, for a sharp screen; at that size, for any other; and at the size a card draws
    // it on a phone. The small file has "-small" before ".webp", the card's file "-card". A
    // card names its two files and the browser takes the one that fits the screen: on a phone
    // the small file holds three to seven times the pixels the card draws.
    public static class WorkPictures
    {
        // The computer's screen: 1440 by 900, and the small file half of that.
        public const int DesktopWidth = 1440;

        public const int DesktopHeight = 900;

        public const int DesktopSmallWidth = 720;

        public const int DesktopSmallHeight = 450;

        // The phone's screen: 390 by 844, taken at twice that size.
        public const int PhoneWidth = 780;

        public const int PhoneHeight = 1688;

        public const int PhoneSmallWidth = 390;

        public const int PhoneSmallHeight = 844;

        // The card's files: a third of the computer's large file, 480 by 300, and a quarter of
        // the phone's, 195 by 422. A page gives a picture the width and the height of its
        // small file, which has the same shape, so only the widths are needed here.
        public const int DesktopCardWidth = 480;

        public const int PhoneCardWidth = 195;

        private const string Extension = ".webp";

        private const string SmallMark = "-small";

        private const string CardMark = "-card";

        // The small file beside a large one: "/img/work/x-phone.webp" gives
        // "/img/work/x-phone-small.webp". A path that is not a WebP file is given back as it
        // is, so a picture changed by hand to another kind still shows, at one size.
        public static string Small(string path) => Beside(path, SmallMark);

        // The card's file beside a large one: "/img/work/x-phone.webp" gives
        // "/img/work/x-phone-card.webp", by the same rule.
        public static string Card(string path) => Beside(path, CardMark);

        private static string Beside(string path, string mark)
        {
            if (string.IsNullOrEmpty(path) || !path.EndsWith(Extension, StringComparison.Ordinal))
            {
                return path;
            }

            return path.Substring(0, path.Length - Extension.Length) + mark + Extension;
        }
    }
}
