// Delete Vector Graphics from a PDF Page
//
// Demonstrates how to use GraphicsAbsorber to collect vector graphic elements from a specific page
// and remove them with Page.DeleteGraphics, then save the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 15 exists (pages are 1‑based)
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document has fewer than 15 pages.");
                return;
            }

            // Get page 15
            Page page = doc.Pages[15];

            // Absorb all vector graphic elements on the page and delete them
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);                     // Collect graphics from the page
                GraphicElementCollection graphics = absorber.Elements; // The collected graphics
                Console.WriteLine($"Extracted {graphics.Count} graphic elements from page 15.");

                // Delete the collected graphics from the page
                page.DeleteGraphics(graphics);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
