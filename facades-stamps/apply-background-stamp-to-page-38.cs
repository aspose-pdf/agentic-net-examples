// Apply Background Stamp to Page 38 of a PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileStamp to add a background stamp taken from page
// 38 of the same document, applying it only to that page and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the source PDF to the file stamp processor.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);

            // Create a Stamp object that carries the stamp settings.
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            // Use page 38 of the same document as the stamp content (any content can be used).
            stamp.BindPdf(inputPath, 38);
            // Apply the stamp only to page 38 of the target document.
            stamp.Pages = new[] { 38 };
            // Place the stamp behind existing page content.
            stamp.IsBackground = true;
            // No rotation (0 degrees).
            stamp.Rotation = 0;

            // Apply the configured stamp.
            fileStamp.AddStamp(stamp);

            // Save the resulting PDF.
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
