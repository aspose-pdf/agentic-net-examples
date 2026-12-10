// Apply Image Stamp to Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, configure an image stamp of 200x100 points, apply it
// only to page 8, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPdfPath = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Configure the stamp (image, size, target page, etc.)
            // ------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImagePath);          // use the PNG/JPG as stamp content
            stamp.SetImageSize(200, 100);             // width x height in points (1 pt = 1/72 inch)
            stamp.Pages = new[] { 8 };                // apply only to page 8 (1‑based index)
            stamp.IsBackground = false;              // place stamp on top of existing content
            // Optional positioning – uncomment and adjust if a specific location is required
            // stamp.SetOrigin(100, 100);

            // ------------------------------------------------------------
            // 2. Apply the stamp to the PDF using PdfFileStamp
            // ------------------------------------------------------------
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdfPath);
                pdfStamp.AddStamp(stamp);   // single‑argument overload
                pdfStamp.Save(outputPdfPath);
            }

            Console.WriteLine($"Stamp applied and saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
