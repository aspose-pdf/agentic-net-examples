// Rotate Image Stamp on a Specific PDF Page
//
// Demonstrates how to load a PDF with PdfFileStamp, apply a rotated image stamp to page 37 in the
// foreground, and save the result.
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
        const string stampImage = "stamp.png";
        const string outputPdf = "output.pdf";
        const int targetPage = 37;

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

        // Bind the source PDF to the PdfFileStamp facade
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);

            // Configure a Stamp object for the image
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImage);          // use the PNG as the stamp source
            stamp.Rotation = 270;                 // rotate 270 degrees
            stamp.IsBackground = false;           // place stamp in the foreground
            stamp.Pages = new[] { targetPage };   // apply only to page 37

            // Apply the stamp
            pdfStamp.AddStamp(stamp);

            // Save the modified PDF
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
