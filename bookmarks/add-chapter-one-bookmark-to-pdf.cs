// Add Top-Level Bookmark to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, creating a top‑level bookmark that links to a
// specific page, and saving the modified document.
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
        const string outputPath = "chapter1.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Create a top‑level bookmark (outline item)
            OutlineItemCollection bookmark = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Chapter One",
                Action = new GoToAction(doc.Pages[5])
            };

            // Add the bookmark to the document's outline collection
            doc.Outlines.Add(bookmark);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
