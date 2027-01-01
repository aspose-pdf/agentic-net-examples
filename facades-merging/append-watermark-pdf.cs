// Append Watermark PDF to Existing PDF
//
// Shows how to load two PDFs with Aspose.Pdf, append all pages of a watermark PDF to the end of
// another PDF, and save the combined document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath     = "input.pdf";      // original PDF
        const string watermarkPath = "watermark.pdf";  // PDF to append as watermark
        const string outputPath    = "combined.pdf";   // result file

        // Verify that both source files exist
        if (!File.Exists(inputPath) || !File.Exists(watermarkPath))
        {
            Console.Error.WriteLine("Input PDF or watermark PDF not found.");
            return;
        }

        try
        {
            // Load both PDFs inside using blocks for deterministic disposal
            using (Document target = new Document(inputPath))
            using (Document watermark = new Document(watermarkPath))
            {
                // Append all pages from the watermark document to the end of the target document.
                // Pages are 1‑based; inserting at Count+1 places them after the last page.
                target.Pages.Insert(target.Pages.Count + 1, watermark.Pages);

                // Save the combined document
                target.Save(outputPath);
            }

            Console.WriteLine($"Combined PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}