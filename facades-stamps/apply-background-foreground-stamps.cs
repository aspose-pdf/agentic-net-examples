// Apply Background and Foreground Stamps to PDF Pages
//
// Demonstrates loading a PDF with PdfFileStamp, adding an image as a background stamp on page 1 and
// a foreground stamp on page 2, then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputPdf = "stamped_output.pdf";
        const string bgImage   = "background.png";   // image for background stamp
        const string fgImage   = "foreground.png";   // image for foreground stamp

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(bgImage) || !File.Exists(fgImage))
        {
            Console.Error.WriteLine("One or both stamp images not found.");
            return;
        }

        // PdfFileStamp implements IDisposable – wrap it in a using block.
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Load the source PDF.
            pdfStamp.BindPdf(inputPdf);

            // ----- Background stamp on page 1 -----
            var backgroundStamp = new Aspose.Pdf.Facades.Stamp();
            backgroundStamp.BindImage(bgImage);
            backgroundStamp.IsBackground = true;          // place behind existing content
            backgroundStamp.Pages = new[] { 1 };           // apply only to page 1
            pdfStamp.AddStamp(backgroundStamp);

            // ----- Foreground stamp on page 2 -----
            var foregroundStamp = new Aspose.Pdf.Facades.Stamp();
            foregroundStamp.BindImage(fgImage);
            foregroundStamp.IsBackground = false;         // place in front of existing content
            foregroundStamp.Pages = new[] { 2 };           // apply only to page 2
            pdfStamp.AddStamp(foregroundStamp);

            // Save the modified PDF.
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
