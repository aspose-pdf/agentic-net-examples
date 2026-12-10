// Stamp GIF Image on a Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, bind a GIF image as a stamp, apply it to page 41, and
// save the stamped document.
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
        const string gifImage = "stamp.gif";
        const string outputPdf = "output.pdf";
        const int pageNumber = 41; // 1‑based page index

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(gifImage))
        {
            Console.Error.WriteLine($"GIF image not found: {gifImage}");
            return;
        }

        // PdfFileStamp implements IDisposable; use using for deterministic cleanup
        using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
        {
            // Load the source PDF
            pdfFileStamp.BindPdf(inputPdf);

            // Create a Stamp object, bind the GIF image and configure it
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(gifImage);               // use the GIF as the stamp content
            stamp.Pages = new[] { pageNumber };      // apply only to page 41
            stamp.IsBackground = false;              // place stamp on top of existing content
            // Position the stamp – (0,0) is the lower‑left corner of the page.
            // Adjust as needed; here we place it at the lower‑left corner.
            stamp.SetOrigin(0, 0);

            // Apply the configured stamp to the PDF
            pdfFileStamp.AddStamp(stamp);

            // Save the stamped PDF
            pdfFileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
