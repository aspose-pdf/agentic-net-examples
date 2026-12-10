// Add Image Stamp with Alternative Text to PDF Page 5
//
// Loads a PDF, creates an ImageStamp from a PNG, sets its alternative text for accessibility,
// positions it on page 5, and saves the updated document.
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
        const string stampPath = "logo.png";

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The PDF contains fewer than 5 pages.");
                return;
            }

            // Create an ImageStamp and set its alternative text for accessibility
            ImageStamp imgStamp = new ImageStamp(stampPath);
            imgStamp.AlternativeText = "Company logo";

            // Position the stamp – use alignment together with XIndent/YIndent instead of a non‑existent Margin property
            imgStamp.HorizontalAlignment = HorizontalAlignment.Center;
            imgStamp.VerticalAlignment   = VerticalAlignment.Top;
            imgStamp.XIndent = 10; // left offset in points (adjust as needed)
            // imgStamp.YIndent = 0; // optional top offset; default is 0 when using Top alignment

            // Add the stamp to page 5
            doc.Pages[5].AddStamp(imgStamp);

            // Save the modified PDF (PDF format is the default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with image stamp to '{outputPath}'.");
    }
}
