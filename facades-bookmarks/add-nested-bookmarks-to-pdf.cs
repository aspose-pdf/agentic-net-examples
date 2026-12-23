// Create Three-Level Nested Bookmarks in a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, building a three‑level bookmark hierarchy (volume,
// chapter, section) and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document.
            Document doc = new Document(inputPath);

            // ----- Build the bookmark hierarchy -----
            // Top‑level bookmark "Volume 1" → page 1.
            OutlineItemCollection volume = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Volume 1",
                Action = new GoToAction(doc.Pages[1]) // page numbers are 1‑based
            };

            // Child bookmark "Chapter 1" → page 2.
            OutlineItemCollection chapter = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Chapter 1",
                Action = new GoToAction(doc.Pages[2])
            };

            // Sub‑child bookmark "Section 1.1" → page 3.
            OutlineItemCollection section = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Section 1.1",
                Action = new GoToAction(doc.Pages[3])
            };

            // Nest the items: section under chapter, chapter under volume.
            chapter.Add(section);
            volume.Add(chapter);

            // Add the top‑level item to the document's outline collection.
            doc.Outlines.Add(volume);

            // Save the modified PDF.
            doc.Save(outputPath);

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
