// Stamp BMP Image on Specific PDF Page with Rotation
//
// Demonstrates how to load a PDF with PdfFileStamp, bind a BMP image as a stamp, set its size to
// 250x250 points, rotate it 180 degrees, and apply it only to page 59 before saving the result.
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
        const string bmpImage = "stamp.bmp";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bmpImage))
        {
            Console.Error.WriteLine($"BMP image not found: {bmpImage}");
            return;
        }

        // Configure the stamp (image, size, rotation, target page)
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(bmpImage);               // bind the BMP image
        stamp.SetImageSize(250, 250);            // set size to 250x250 points
        stamp.Rotation = 180;                    // rotate 180 degrees
        stamp.Pages = new[] { 59 };              // apply only to page 59 (1‑based index)
        // Optional: set origin if you need a specific position on the page
        // stamp.SetOrigin(0, 0);

        // Apply the stamp to the PDF
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
