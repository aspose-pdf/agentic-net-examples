// Add Image Stamp to PDF Page Center
//
// Demonstrates how to load a PDF with PdfFileStamp, bind a PNG image as a stamp, position it at the
// center of a specific page (page 48), and save the stamped document.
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
        const string imagePng  = "stamp.png";
        const string outputPdf = "output.pdf";
        const int    pageIndex = 48; // 1‑based page number

        // Verify files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePng))
        {
            Console.Error.WriteLine($"Image file not found: {imagePng}");
            return;
        }

        // Determine page size to compute its centre
        double pageWidth, pageHeight;
        using (Document doc = new Document(inputPdf))
        {
            if (pageIndex < 1 || pageIndex > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageIndex} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            PageInfo info = doc.Pages[pageIndex].PageInfo;
            pageWidth  = info.Width;
            pageHeight = info.Height;
        }

        // Centre coordinates (double for calculation, cast to float for SetOrigin)
        double centerX = pageWidth  / 2.0;
        double centerY = pageHeight / 2.0;

        // Configure the stamp (Aspose.Pdf.Facades.Stamp)
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(imagePng);                     // bind the PNG image to the stamp
        stamp.SetOrigin((float)centerX, (float)centerY); // SetOrigin expects float values
        stamp.IsBackground = false;                   // foreground (over existing content)
        stamp.Pages = new[] { pageIndex };            // apply only to the requested page
        // Optional: stamp.Opacity = 1.0F; // fully opaque

        // Apply the stamp to the PDF using PdfFileStamp
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);   // load the target PDF
            fileStamp.AddStamp(stamp);     // add the configured stamp
            fileStamp.Save(outputPdf);     // write the stamped PDF
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
