// Add JPEG Stamp to Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a JPEG image as a stamp, positioning it at
// (200,200) on page 43, and saving the resulting PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath    = "input.pdf";   // source PDF
        const string imagePath  = "stamp.jpg";   // JPEG to bind as stamp
        const string outputPath = "output.pdf";  // result PDF

        // Verify that required files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Bind the source PDF to the PdfFileStamp object
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(pdfPath);

            // Create a Stamp object that holds the image and positioning information
            Stamp stamp = new Stamp();
            stamp.BindImage(imagePath);          // bind the JPEG image
            stamp.SetOrigin(200, 200);           // lower‑left corner at (200,200)
            stamp.Pages = new[] { 43 };          // apply only to page 43
            stamp.IsBackground = false;         // place stamp in front of existing content (optional)

            // Add the configured stamp to the file stamp processor
            fileStamp.AddStamp(stamp);

            // Save the resulting PDF
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
