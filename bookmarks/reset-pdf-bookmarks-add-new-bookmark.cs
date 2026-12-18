// Reset PDF Bookmarks and Add a New Top-Level Bookmark
//
// Loads a PDF, clears all existing bookmarks, creates a new top-level bookmark named "New Start" on
// page 1, and saves the modified document as reset.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "reset.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Remove all existing bookmarks
            doc.Outlines.Clear();

            // Create a new top‑level bookmark that points to the first page
            OutlineItemCollection newBookmark = new OutlineItemCollection(doc.Outlines);
            newBookmark.Title = "New Start";
            // Use a simple Fit destination (the whole page is shown). You can also use XYZExplicitDestination for a specific view.
            newBookmark.Destination = new FitExplicitDestination(doc.Pages[1]);

            // Add the bookmark to the document's outline collection
            doc.Outlines.Add(newBookmark);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks reset and saved to '{outputPath}'.");
    }
}
