namespace DenidimWeb.Services.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using DenidimWeb.Web.ViewModels;

    // How a list is read out of one text of a page kept in the database: a point to a line, and
    // the parts of a point parted by "|". One text and not a table of its own for every list, so
    // that a block of a page is one field in the admin panel.
    internal static class PageLines
    {
        // The lines of a text that have something on them, each without the spaces around it.
        public static IReadOnlyList<string> Of(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return Array.Empty<string>();
            }

            return text
                .Split('\n')
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();
        }

        // The parts of one line, each without the spaces around it.
        public static string[] Parts(string line)
        {
            return line.Split('|').Select(x => x.Trim()).ToArray();
        }

        // One part by its place, or null when the line is shorter than that or the part is
        // empty.
        public static string Part(string[] parts, int index)
        {
            return index < parts.Length && parts[index].Length > 0 ? parts[index] : null;
        }

        // The points of a list whose lines are "title | text", the commonest kind, which more
        // than one kind of page shows.
        public static List<PagePointViewModel> Points(string text)
        {
            return Of(text)
                .Select(Parts)
                .Select(parts => new PagePointViewModel
                {
                    Title = Part(parts, 0),
                    Text = Part(parts, 1),
                })
                .ToList();
        }
    }
}
