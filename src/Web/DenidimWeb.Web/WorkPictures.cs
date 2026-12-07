namespace DenidimWeb.Web
{
    using System;

    // The two pictures of an example site: its first screen on a computer and on a phone. The
    // row of the example names the large file of each. The small file beside it and the sizes
    // of both are found here by a rule, so the database holds one path for each picture and
    // not four values that could disagree.
    //
    // Each picture is kept twice under wwwroot/img/work: taken at twice the size it is drawn
    // at, for a sharp screen, and at that size, for any other. The small file has "-small"
    // before ".webp".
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

        private const string Extension = ".webp";

        private const string SmallMark = "-small";

        // The small file beside a large one: "/img/work/x-phone.webp" gives
        // "/img/work/x-phone-small.webp". A path that is not a WebP file is given back as it
        // is, so a picture changed by hand to another kind still shows, at one size.
        public static string Small(string path)
        {
            if (string.IsNullOrEmpty(path) || !path.EndsWith(Extension, StringComparison.Ordinal))
            {
                return path;
            }

            return path.Substring(0, path.Length - Extension.Length) + SmallMark + Extension;
        }
    }
}
