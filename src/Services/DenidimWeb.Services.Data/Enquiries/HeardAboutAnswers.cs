namespace DenidimWeb.Services.Data.Enquiries
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Enquiries;

    // The answers to "How did you hear about us?" a form offers, and how the word a form posts is
    // read back.
    public static class HeardAboutAnswers
    {
        // In the order a form offers them. "Not said" is the empty choice above them.
        public static readonly IReadOnlyList<HeardAbout> Answers = new[]
        {
            HeardAbout.GoogleSearch,
            HeardAbout.GoogleMaps,
            HeardAbout.Facebook,
            HeardAbout.Instagram,
            HeardAbout.LinkedIn,
            HeardAbout.Recommended,
            HeardAbout.CustomerSite,
            HeardAbout.WeGotInTouch,
            HeardAbout.SomewhereElse,
        };

        // The list as a form shows it, with the answer of the given word chosen. Both forms show
        // the same list, so it is put together here once.
        public static IReadOnlyList<HeardAboutChoiceViewModel> ChoicesFor(string word)
        {
            HeardAbout chosen = Read(word);

            return Answers
                .Select(answer => new HeardAboutChoiceViewModel
                {
                    Word = answer.ToString(),
                    Line = LineOf(answer),
                    Chosen = answer == chosen,
                })
                .ToList();
        }

        // The answer a form's word names, or "not said" for anything else. The word is compared
        // with the list itself: Enum.TryParse would also take "5" or "99" for an answer.
        public static HeardAbout Read(string word)
        {
            return Answers.FirstOrDefault(
                answer => string.Equals(answer.ToString(), word?.Trim(), StringComparison.Ordinal),
                HeardAbout.NotSaid);
        }

        // The line a visitor reads for an answer, on a form and in an email. "Not said" has
        // none: a form shows its own first line in its place, and an email its own words.
        public static string LineOf(HeardAbout answer)
        {
            return answer switch
            {
                HeardAbout.GoogleSearch => "Google search",
                HeardAbout.GoogleMaps => "Google Maps",
                HeardAbout.Facebook => "Facebook",
                HeardAbout.Instagram => "Instagram",
                HeardAbout.LinkedIn => "LinkedIn",
                HeardAbout.Recommended => "Someone recommended you",
                HeardAbout.CustomerSite => "A website you built",
                HeardAbout.WeGotInTouch => "You got in touch with me",
                HeardAbout.SomewhereElse => "Somewhere else",
                _ => null,
            };
        }
    }
}
