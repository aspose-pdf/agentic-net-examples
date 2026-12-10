// Add JPEG Stamp to PDF Page 27
//
// Loads a PDF, binds a JPEG image as a stamp, applies it to page 27, and saves the stamped PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string jpegImage = "stamp.jpg";
        const string outputPdf = "output.pdf";
        const int pageNumber = 27;

        // Verify required files exist.
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(jpegImage))
        {
            Console.Error.WriteLine($"JPEG image not found: {jpegImage}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Create a Facades Stamp and bind the JPEG image to it.
            // ------------------------------------------------------------
            var imageStamp = new Aspose.Pdf.Facades.Stamp();
            imageStamp.BindImage(jpegImage);               // bind the image file
            imageStamp.SetImageSize(200, 200);             // optional size (width, height) in points
            imageStamp.SetOrigin(0, 0);                    // position on the page (lower‑left corner)
            imageStamp.Pages = new[] { pageNumber };      // apply only to page 27
            imageStamp.IsBackground = false;              // false = foreground (on top of content)

            // ------------------------------------------------------------
            // 2. Use PdfFileStamp to apply the configured Stamp to the PDF.
            // ------------------------------------------------------------
            using (var fileStamp = new PdfFileStamp())
            {
                fileStamp.BindPdf(inputPdf);   // load the target PDF
                fileStamp.AddStamp(imageStamp); // add the prepared stamp
                fileStamp.Save(outputPdf);      // write the stamped PDF
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
