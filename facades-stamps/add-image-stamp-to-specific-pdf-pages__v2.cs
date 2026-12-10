// Add Image Stamp to Specific PDF Pages
//
// Demonstrates loading a PDF with PdfFileStamp, configuring an image stamp with compression
// quality, applying it to pages 1, 4, and 7, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "contract.pdf";
        const string outputPdf = "contract_multi.pdf";
        const string stampImage = "stamp.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Configure the image stamp.
        var imgStamp = new Stamp();
        imgStamp.BindImage(stampImage);
        imgStamp.Quality = 50;               // compression quality (0‑100)
        imgStamp.IsBackground = false;      // place stamp on top of page content
        imgStamp.Pages = new[] { 1, 4, 7 };   // target pages (1‑based indexing)

        // PdfFileStamp implements IDisposable.
        using (var pdfStamp = new PdfFileStamp())
        {
            // Load the source PDF.
            pdfStamp.BindPdf(inputPdf);

            // Add the prepared stamp – AddStamp accepts exactly one Stamp argument.
            pdfStamp.AddStamp(imgStamp);

            // Save the stamped PDF.
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
