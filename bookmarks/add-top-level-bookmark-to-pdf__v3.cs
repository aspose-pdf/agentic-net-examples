// Add Top-Level Bookmark to PDF
//
// Shows how to load a PDF, create a top‑level bookmark that navigates to page 1, and save the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "cover.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a top‑level bookmark (outline item) for page 1
            OutlineItemCollection coverBookmark = new OutlineItemCollection(doc.Outlines);
            coverBookmark.Title = "Cover";
            // Set the action to navigate to the first page
            coverBookmark.Action = new GoToAction(doc.Pages[1]);

            // Add the bookmark to the document's outline collection
            doc.Outlines.Add(coverBookmark);

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
