// Apply PDF Page as Background Stamp on a Specific Page
//
// Demonstrates how to use PdfFileStamp to stamp a PDF page onto another page as a background,
// positioning it at the lower‑left corner and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileStamp implements IDisposable, so wrap it in a using block.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            // Load the source PDF that will receive the stamp.
            fileStamp.BindPdf(inputPath);

            // Create a Stamp object that defines what will be stamped.
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            // Use page 40 of the same PDF as the stamp content (can be any PDF/page).
            stamp.BindPdf(inputPath, 40);
            // Position the stamp at the lower‑left corner (0,0).
            stamp.SetOrigin(0, 0);
            // Place the stamp behind the existing page content.
            stamp.IsBackground = true;
            // Apply the stamp only to page 40 of the target document.
            stamp.Pages = new[] { 40 };

            // Add the configured stamp to the PdfFileStamp instance.
            fileStamp.AddStamp(stamp);

            // Save the modified PDF.
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
