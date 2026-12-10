// Add PNG Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a PNG image as a stamp, setting its size to
// 150x150 points, applying it to page 42, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string pngPath = "stamp.png";
        const string outputPath = "output.pdf";
        const int targetPage = 42;
        const float width = 150f;
        const float height = 150f;

        // Verify source files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(pngPath))
        {
            Console.Error.WriteLine($"Image not found: {pngPath}");
            return;
        }

        // PdfFileStamp is only responsible for applying a prepared Stamp object.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            // Load the target PDF
            fileStamp.BindPdf(pdfPath);

            // Prepare the image stamp
            Stamp stamp = new Stamp();
            stamp.BindImage(pngPath);               // bind the PNG image
            stamp.SetImageSize(width, height);      // set size to 150x150 points
            stamp.SetOrigin(0, 0);                  // position (lower‑left corner). Adjust as needed.
            stamp.Pages = new[] { targetPage };     // apply only to page 42
            stamp.IsBackground = false;             // place on top of existing content

            // Apply the stamp to the PDF
            fileStamp.AddStamp(stamp);

            // Save the result
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
