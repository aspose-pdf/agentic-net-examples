// Add Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, creating an image stamp, setting its origin and
// size, applying it to page 21, and saving the result.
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
        const string outputPath = "stamped_output.pdf";
        const string stampImagePath = "stamp.png"; // image used as the stamp content

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // PdfFileStamp implements IDisposable – ensure deterministic disposal
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            // Load the source PDF that will receive the stamp
            fileStamp.BindPdf(inputPath);

            // ------------------------------------------------------------
            // Create and configure the Stamp object (the *what* to stamp)
            // ------------------------------------------------------------
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            // Bind an image (or another PDF page) that will be used as the stamp content
            stamp.BindImage(stampImagePath);

            // Position – lower‑left corner of the stamp (in points)
            stamp.SetOrigin(50, 50);               // X = 50, Y = 50
            // Size – width and height of the stamp (in points)
            stamp.SetImageSize(150, 100);          // Width = 150, Height = 100

            // Target pages – apply the stamp only to page 21 (1‑based index)
            stamp.Pages = new[] { 21 };
            // Optional: place the stamp in front of existing content (false = in front)
            stamp.IsBackground = false;

            // Apply the configured stamp to the document
            fileStamp.AddStamp(stamp);

            // Save the resulting PDF
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPath}'.");
    }
}
