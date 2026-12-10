// Add and Position PdfPageStamp on a PDF Page
//
// Demonstrates loading a PDF, creating a PdfPageStamp from an existing page, positioning it at
// specific coordinates, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document does not contain a page 4.");
                return;
            }

            // Create a PdfPageStamp from the same PDF (page 4 will be used as the stamp source)
            // Core API constructor: PdfPageStamp(string filePath, int pageNumber)
            PdfPageStamp pageStamp = new PdfPageStamp(inputPath, 4);

            // Position the stamp at (150, 150) – use XIndent/YIndent for absolute coordinates
            pageStamp.XIndent = 150;
            pageStamp.YIndent = 150;

            // Add the stamp to page 4 of the target document
            doc.Pages[4].AddStamp(pageStamp);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
