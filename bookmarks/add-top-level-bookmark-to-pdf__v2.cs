// Add Top-Level Bookmark to PDF
//
// Loads a PDF, verifies it has at least 60 pages, creates a top‑level bookmark titled "Chapter
// Three" that points to page 60 using a FitExplicitDestination, adds it to the document outline,
// and saves the result.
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
        const string outputPath = "chapter3_parent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 60 pages
            if (doc.Pages.Count < 60)
            {
                Console.Error.WriteLine("The document has fewer than 60 pages.");
                return;
            }

            // Create a top‑level bookmark (outline) that points to page 60
            OutlineItemCollection chapter = new OutlineItemCollection(doc.Outlines);
            chapter.Title = "Chapter Three";
            // Use a FitExplicitDestination to jump to the whole page
            chapter.Destination = new FitExplicitDestination(doc.Pages[60]);
            // Add the bookmark to the document's outline collection
            doc.Outlines.Add(chapter);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
