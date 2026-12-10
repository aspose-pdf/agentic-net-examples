// Rotate Image Stamp on a Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, binding an image stamp, rotating it 45 degrees,
// applying it only to page 4, and saving the result.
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
        const string imagePath = "stamp.png";
        const string outputPdf = "output.pdf";

        // Verify input files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Create and configure a Facades Stamp (image, rotation, pages)
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(imagePath);          // bind the PNG that will be stamped
        stamp.Rotation = 45;                 // rotate 45 degrees (degrees, not enum)
        stamp.IsBackground = false;         // place on top of existing content
        stamp.Pages = new[] { 4 };           // apply only to page 4 (1‑based index)

        // ------------------------------------------------------------
        // 2. Apply the configured stamp to the target PDF using PdfFileStamp
        // ------------------------------------------------------------
        var pdfFileStamp = new PdfFileStamp();
        pdfFileStamp.BindPdf(inputPdf);      // load the PDF to be stamped
        pdfFileStamp.AddStamp(stamp);        // add the single stamp instance
        pdfFileStamp.Save(outputPdf);        // write the result

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
