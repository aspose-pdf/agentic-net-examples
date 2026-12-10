// Add JPEG Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, obtaining a page's height, and stamping a JPEG image at (0,
// pageHeight/2) on page 49 using PdfFileStamp.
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
        const string inputPdf   = "input.pdf";
        const string imageJpeg  = "stamp.jpg";
        const string outputPdf  = "stamped_output.pdf";
        const int    targetPage = 49;

        // Verify input files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imageJpeg))
        {
            Console.Error.WriteLine($"Image file not found: {imageJpeg}");
            return;
        }

        // Retrieve the height of the target page (pages are 1‑based)
        double pageHeight;
        using (Document doc = new Document(inputPdf))
        {
            if (targetPage < 1 || targetPage > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPage} out of range. Document has {doc.Pages.Count} pages.");
                return;
            }
            pageHeight = doc.Pages[targetPage].PageInfo.Height;
        }

        // Create a PdfFileStamp, bind the source PDF and configure the image stamp
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);

            // Configure the stamp that contains the JPEG image
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindImage(imageJpeg);                       // bind the JPEG image
            stamp.SetOrigin(0f, (float)(pageHeight / 2.0));   // position (0, pageHeight/2) – float parameters
            stamp.Pages = new[] { targetPage };               // apply only to page 49
            stamp.IsBackground = false;                       // foreground (over existing content)

            // Add the configured stamp to the PDF and save
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
