// Add JPEG Image Stamp to Specific PDF Page
//
// Demonstrates how to load a PDF with PdfFileStamp, bind a JPEG image as a stamp, set its size and
// position, target page 55, and save the modified document.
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
        const string imagePath = "stamp.jpg";
        const string outputPdf = "output.pdf";

        // Verify that the source PDF and image exist.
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

        // Build the stamp: bind the JPEG, set size and origin, target page 55.
        var stamp = new Stamp();
        stamp.BindImage(imagePath);          // bind the JPEG image
        stamp.SetImageSize(500, 200);        // width = 500, height = 200
        stamp.SetOrigin(100, 100);           // lower‑left corner at (100,100)
        stamp.Pages = new[] { 55 };          // apply only to page 55
        stamp.IsBackground = false;         // place stamp in front of existing content

        // Apply the stamp to the PDF.
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);
            fileStamp.AddStamp(stamp);      // AddStamp accepts a single Stamp instance
            fileStamp.Save(outputPdf);
        }
    }
}
