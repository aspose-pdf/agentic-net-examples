// Add Top-Level Bookmark to PDF
//
// Demonstrates loading a PDF, creating a top‑level bookmark named "Cover" that points to page 1,
// and saving the modified document.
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
        const string outputPath = "cover.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a top‑level bookmark named "Cover" that points to page 1
            OutlineItemCollection cover = new OutlineItemCollection(doc.Outlines);
            cover.Title = "Cover";
            // Use a FitExplicitDestination (or XYZExplicitDestination) to define the target page
            cover.Destination = new FitExplicitDestination(doc.Pages[1]);
            // Add the bookmark to the document's outline collection
            doc.Outlines.Add(cover);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}