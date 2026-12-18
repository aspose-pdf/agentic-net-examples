// Add Top-Level Bookmarks to PDF
//
// Demonstrates loading a PDF, creating top‑level bookmarks that navigate to specific pages, and
// saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for GoToAction

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "multipart.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // --- Part A bookmark on page 3 ---
            var partA = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Part A",
                Action = new GoToAction(doc.Pages[3])
            };
            doc.Outlines.Add(partA);

            // --- Part B bookmark on page 15 ---
            var partB = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Part B",
                Action = new GoToAction(doc.Pages[15])
            };
            doc.Outlines.Add(partB);

            // --- Part C bookmark on page 27 ---
            var partC = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Part C",
                Action = new GoToAction(doc.Pages[27])
            };
            doc.Outlines.Add(partC);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
