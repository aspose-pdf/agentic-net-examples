// Apply Image Stamp to First Page of PDF
//
// Demonstrates loading a PDF with PdfFileStamp, creating an image stamp, positioning it on the
// first page, and saving the stamped PDF.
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
        const string inputPdf  = "input.pdf";
        const string outputPdf = "stamped_output.pdf";
        const string stampImg  = "stamp.png";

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

        // -------------------------------------------------------------------
        // Create a Facades.Stamp based on the image. This is the type that
        // PdfFileStamp.AddStamp expects.
        // -------------------------------------------------------------------
        var imageStamp = new Aspose.Pdf.Facades.Stamp();
        imageStamp.BindImage(stampImg);          // bind the PNG as the stamp content
        imageStamp.IsBackground = false;        // overlay (true would place it behind content)
        imageStamp.Opacity = 1.0f;               // fully opaque (adjust if needed)
        imageStamp.Pages = new[] { 1 };          // apply only to the first page

        // Optional: centre the stamp on the first page.
        // We need the page dimensions, which we obtain via a temporary Document.
        var tempDoc = new Document(inputPdf);
        var firstPage = tempDoc.Pages[1];
        float pageWidth  = (float)firstPage.PageInfo.Width;   // cast double → float
        float pageHeight = (float)firstPage.PageInfo.Height;  // cast double → float
        // Set the origin to the centre of the page. The stamp will be drawn
        // with its lower‑left corner at this point.
        imageStamp.SetOrigin(pageWidth / 2, pageHeight / 2);

        // -------------------------------------------------------------------
        // Apply the stamp using PdfFileStamp.
        // -------------------------------------------------------------------
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);   // load the source PDF
            pdfStamp.AddStamp(imageStamp); // add the prepared stamp
            pdfStamp.Save(outputPdf);      // write the result
        }

        Console.WriteLine($"Image stamp applied to page 1 and saved as '{outputPdf}'.");
    }
}
