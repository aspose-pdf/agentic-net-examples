// Add Glossary Bookmark to PDF
//
// Demonstrates how to load a PDF, create a top‑level bookmark that points to a specific page, set
// it to open by default, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // GoToAction lives here

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "glossary.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a top‑level bookmark (OutlineItemCollection is both the collection node and the item)
            OutlineItemCollection bookmark = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Glossary",
                // Use the non‑obsolete constructor that takes a Page instance
                Action = new GoToAction(doc.Pages[45]),
                Open = true
            };

            // Add the bookmark to the document's root outline collection
            doc.Outlines.Add(bookmark);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
