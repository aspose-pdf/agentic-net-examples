// Add Image Stamp with JPEG Quality to a PDF Page
//
// Loads a PDF, creates an image stamp with JPEG quality 55, positions it at (80,120) on page 4, and
// saves the stamped document as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "invoice.pdf";
        const string outputPdf = "invoice_q55.pdf";
        const string stampImage = "stamp.png"; // path to the image to be used as stamp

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

        try
        {
            // ------------------------------------------------------------
            // Build the stamp (Aspose.Pdf.Facades.Stamp) and configure it.
            // ------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImage);   // use the image as the stamp source
            stamp.Quality = 55;            // JPEG quality (0‑100)
            stamp.SetOrigin(80, 120);      // position on the page
            stamp.Pages = new[] { 4 };     // apply only to page 4
            stamp.IsBackground = false;   // place in front of existing content

            // ------------------------------------------------------------
            // Apply the stamp using PdfFileStamp.
            // ------------------------------------------------------------
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);
                pdfStamp.AddStamp(stamp);   // single‑argument method
                pdfStamp.Save(outputPdf);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
