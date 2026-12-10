// Copy Graphics from Page 11 to Page 12
//
// Demonstrates loading a PDF, extracting the drawing operators from page 11 and appending them to
// page 12, then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document must contain at least 12 pages.");
                return;
            }

            // Get source (page 11) and target (page 12) pages
            Page sourcePage = doc.Pages[11];
            Page targetPage = doc.Pages[12];

            // Copy all drawing operators (graphics) from page 11 to page 12.
            // Aspose.Pdf does not expose ExtractGraphics / AddGraphics in the core API.
            // The graphics are represented by the page's operator collection (page.Contents).
            foreach (Operator op in sourcePage.Contents)
            {
                // For a pure graphics copy you could filter by operator type (e.g., PathConstruction, Paint, XObject).
                // Here we simply copy everything, which effectively reproduces the visual content.
                targetPage.Contents.Add(op);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics from page 11 have been added to page 12 and saved as '{outputPath}'.");
    }
}
