// Apply Background Image Stamp to Specific PDF Page
//
// Shows how to bind a PNG image as a background stamp on a chosen PDF page using PdfFileStamp and
// save the modified document.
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
        const int pageNum = 45;

        // Verify required files exist.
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
        // 1. Create and configure a Facades Stamp.
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(imagePath);          // bind the PNG image
        stamp.IsBackground = true;           // place it behind existing content
        stamp.Pages = new[] { pageNum };     // apply only to page 45
        stamp.SetOrigin(0, 0);               // optional – position at lower‑left corner

        // ------------------------------------------------------------
        // 2. Apply the stamp using PdfFileStamp.
        // ------------------------------------------------------------
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);      // load the source PDF
            pdfStamp.AddStamp(stamp);        // add the prepared stamp
            pdfStamp.Save(outputPdf);        // write the result
        }

        Console.WriteLine($"Background stamp applied to page {pageNum} and saved as '{outputPdf}'.");
    }
}
