// Apply Image Stamp to Even Pages of a PDF
//
// Demonstrates loading a PDF, selecting all even‑numbered pages, applying an image stamp with
// custom opacity and position, and saving the result using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string stampImg  = "stamp.png";
        const string outputPdf = "output_stamped.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImg))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImg}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Determine the total number of pages in the source PDF.
            //    PdfFileStamp does not expose a PageCount property; the
            //    correct way is to use PdfFileInfo.
            // ------------------------------------------------------------
            var fileInfo = new PdfFileInfo(inputPdf);
            int pageCount = fileInfo.NumberOfPages;
            fileInfo.Close();

            // ------------------------------------------------------------
            // 2. Build an array that contains all even‑numbered pages.
            //    Aspose uses 1‑based page numbers.
            // ------------------------------------------------------------
            int[] evenPages = Enumerable.Range(1, pageCount)
                                         .Where(p => p % 2 == 0)
                                         .ToArray();

            // ------------------------------------------------------------
            // 3. Configure a Facades Stamp that will carry the image and
            //    positioning options. The Facades Stamp class does not
            //    expose HorizontalAlignment / VerticalAlignment in older
            //    versions, so we position the stamp using SetOrigin.
            //    (0,0) places the image at the lower‑left corner of the page.
            //    Adjust the coordinates as needed for your layout.
            // ------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(stampImg);                     // image source
            stamp.Opacity = 0.5f;                          // semi‑transparent
            stamp.IsBackground = false;                    // in front of content
            stamp.Pages = evenPages;                       // target pages
            stamp.SetOrigin(0, 0);                         // position (X, Y)

            // ------------------------------------------------------------
            // 4. Apply the stamp to the document and save.
            // ------------------------------------------------------------
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);
                pdfStamp.AddStamp(stamp);   // single‑argument overload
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
