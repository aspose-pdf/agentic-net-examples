// Rotate Image Stamp on Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, creating an image stamp, rotating it 45° and
// applying it to page 16 as a foreground element, then saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string stampImage = "stamp.png";
        const string outputPdf  = "output.pdf";
        const int    pageNumber = 16;   // 1‑based page index
        const int    rotation   = 45;   // degrees

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Create and configure the stamp (image stamp)
        Stamp stamp = new Stamp();
        stamp.BindImage(stampImage);          // associate the image with the stamp
        stamp.Rotation = rotation;            // rotate the stamp (degrees)
        stamp.IsBackground = false;           // place stamp in foreground
        stamp.Pages = new[] { pageNumber };   // target page(s) for the stamp
        // Optional: set origin if you need a specific position; otherwise defaults to (0,0)
        // stamp.SetOrigin(100, 200);

        // Apply the stamp to the source PDF
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);   // load the PDF to be stamped
            pdfStamp.AddStamp(stamp);      // add the configured stamp
            pdfStamp.Save(outputPdf);      // write the result
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdf}'.");
    }
}
