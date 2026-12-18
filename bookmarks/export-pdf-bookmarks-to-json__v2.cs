// Extract PDF Bookmarks to JSON
//
// Loads a PDF, walks through all outline items (bookmarks), captures each bookmark's title and its
// destination, and writes the collected data to a JSON file while leaving the PDF unchanged.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // IAppointment and explicit destination types

class Program
{
    // Represents a bookmark entry for JSON output
    private class BookmarkInfo
    {
        public string? Title { get; set; }
        public string? Destination { get; set; }
    }

    static void Main()
    {
        const string pdfPath = "sample.pdf";
        const string jsonPath = "bookmarks.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF without modifying it
        using (Document doc = new Document(pdfPath))
        {
            var bookmarks = new List<BookmarkInfo>();

            // Recursively walk through all outline items (bookmarks)
            void WalkOutline(IEnumerable<OutlineItemCollection> items)
            {
                foreach (var item in items)
                {
                    bookmarks.Add(new BookmarkInfo
                    {
                        Title = item.Title,
                        Destination = GetDestinationString(item.Destination)
                    });

                    // Process child bookmarks, if any
                    if (item.Count > 0)
                        WalkOutline(item);
                }
            }

            WalkOutline(doc.Outlines);

            // Serialize the list to JSON with indentation
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(bookmarks, jsonOptions);
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Bookmarks written to '{jsonPath}'.");
    }

    // Convert a destination (IAppointment) to a readable string
    private static string? GetDestinationString(IAppointment? dest)
    {
        if (dest == null) return null;

        // Most common case: explicit XYZ destination (page + position + zoom)
        if (dest is XYZExplicitDestination xyz)
            return $"Page {xyz.PageNumber}";

        // Fit destination – just the page number
        if (dest is FitExplicitDestination fit)
            return $"Fit Page {fit.PageNumber}";

        // FitH, FitV, FitR, etc. – fallback to generic page number if available
        if (dest is FitHExplicitDestination fitH)
            return $"FitH Page {fitH.PageNumber}";
        if (dest is FitVExplicitDestination fitV)
            return $"FitV Page {fitV.PageNumber}";
        if (dest is FitRExplicitDestination fitR)
            return $"FitR Page {fitR.PageNumber}";

        // Named destination or any other type – use its string representation
        return dest.ToString();
    }
}
