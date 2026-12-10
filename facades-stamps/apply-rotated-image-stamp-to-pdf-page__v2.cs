// Apply Rotated Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, creating an image stamp from a source page, setting its size,
// rotating it 180°, applying it only to page 45, and saving the stamped document.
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

        // Create a Stamp object and configure its appearance and target pages
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Use a page from the source PDF as the stamp content (page 1 in this example)
        stamp.BindPdf(inputPath, 1);
        // Set the desired stamp size (width x height) in points
        stamp.SetImageSize(400, 150);
        // Rotate the stamp 180 degrees
        stamp.Rotation = 180;
        // Apply the stamp only to page 45 (pages are 1‑based)
        stamp.Pages = new[] { 45 };
        // Optional: place the stamp in front of existing content
        stamp.IsBackground = false;

        // Apply the configured stamp to the target PDF
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp); // AddStamp accepts a single Stamp instance
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
