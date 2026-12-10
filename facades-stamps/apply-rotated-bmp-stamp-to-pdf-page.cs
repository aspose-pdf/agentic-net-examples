// Apply Rotated BMP Stamp to Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding a BMP image as a stamp, rotating it 45° and
// applying it only to page 44, then saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string bmpPath = "stamp.bmp";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bmpPath))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpPath}");
            return;
        }

        // Configure the stamp (image, rotation, target page)
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(bmpPath);          // bind the BMP image
        stamp.Rotation = 45;               // rotate 45 degrees
        stamp.Pages = new[] { 44 };        // apply only to page 44 (1‑based index)
        stamp.IsBackground = false;       // overlay on top of existing content (true would place it behind)
        // Optional: set position if needed, e.g. stamp.SetOrigin(100, 200);

        // Apply the stamp to the PDF
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);   // load source PDF
            fileStamp.AddStamp(stamp);     // add the configured stamp
            fileStamp.Save(outputPdf);     // save the result
        }

        Console.WriteLine($"Stamp applied to page 44 and saved as '{outputPdf}'.");
    }
}
