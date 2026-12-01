namespace DenidimWeb.Web.ViewModels
{
    // What the site says when a request ends in an error status and there is no page of its own
    // to show: a page that is not there, a form sent too many times, something that broke.
    // Without it a visitor gets the browser's own blank error screen.
    public class StatusPageViewModel
    {
        public int Code { get; private set; }

        // For the browser tab.
        public string Title { get; private set; }

        public string Heading { get; private set; }

        public string Message { get; private set; }

        public static StatusPageViewModel For(int code)
        {
            return code switch
            {
                404 => new StatusPageViewModel
                {
                    Code = 404,
                    Title = "Page Not Found",
                    Heading = "We can't find that page.",
                    Message = "The address may be mistyped, or the page may have moved.",
                },
                429 => new StatusPageViewModel
                {
                    Code = 429,
                    Title = "Too Many Attempts",
                    Heading = "That's a lot of tries in a short while.",
                    Message = "To keep automated spam out, a form can only be sent so many times in a few minutes. Please wait ten minutes and try again.",
                },
                400 => new StatusPageViewModel
                {
                    Code = 400,
                    Title = "That Didn't Go Through",
                    Heading = "That didn't go through.",
                    Message = "The page had probably been open for a while and its form had expired. Go back, refresh the page and send it again. Nothing was sent.",
                },
                403 => new StatusPageViewModel
                {
                    Code = 403,
                    Title = "No Access",
                    Heading = "This page isn't open to you.",
                    Message = "If you think it should be, sign in with an account that has access.",
                },
                _ when code >= 500 => new StatusPageViewModel
                {
                    Code = code,
                    Title = "Something Went Wrong",
                    Heading = "Something went wrong on our side.",
                    Message = "It isn't anything you did. Please try again in a minute.",
                },
                _ => new StatusPageViewModel
                {
                    Code = code,
                    Title = "That Didn't Work",
                    Heading = "That didn't work.",
                    Message = "Please go back and try again.",
                },
            };
        }
    }
}
