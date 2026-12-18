// Add Introduction Bookmark to PDF
//
// Demonstrates how to load a PDF, create a top‑level bookmark titled "Introduction" that points to
// the first page, and save the updated document.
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
        const string outputPath = "intro.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a top‑level bookmark (outline item) titled "Introduction"
            // and point it to the first page.
            OutlineItemCollection intro = new OutlineItemCollection(doc.Outlines);
            intro.Title = "Introduction";
            // Use a Fit destination so the whole page is shown when the bookmark is activated.
            intro.Destination = new FitExplicitDestination(doc.Pages[1]);
            // Add the bookmark to the document's outline collection.
            doc.Outlines.Add(intro);

            // Save the updated document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
