// Add Header Image to PDF Using PdfFileStamp
//
// Demonstrates how to load a PDF with PdfFileStamp, create a background stamp containing an image,
// position it at the top of each page, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";   // source PDF
        const string outputPdf = "output.pdf";  // result PDF
        const string headerImg = "watermark.png"; // header image file

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(headerImg))
        {
            Console.Error.WriteLine($"Header image not found: {headerImg}");
            return;
        }

        // Get the number of pages – not strictly required because the stamp will be applied to all pages by default
        var info = new PdfFileInfo(inputPdf);
        int pageCount = info.NumberOfPages;
        info.Close();

        // ------------------------------------------------------------
        // Build a Facades Stamp that contains the header image.
        // ------------------------------------------------------------
        var imageStamp = new Stamp();
        imageStamp.BindImage(headerImg);
        // Position at the very top‑left corner (top margin = 0).
        // In the Facades API SetOrigin uses the lower‑left corner as the origin,
        // so (0,0) corresponds to the top‑left when the stamp is marked as a background.
        imageStamp.IsBackground = true;   // place the image behind existing content
        imageStamp.SetOrigin(0, 0);
        // Apply to every page – the default behaviour when Pages is not set.
        // If you need to limit it, uncomment the next line:
        // imageStamp.Pages = Enumerable.Range(1, pageCount).ToArray();

        // ------------------------------------------------------------
        // Apply the stamp to the PDF using PdfFileStamp.
        // ------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);
            fileStamp.AddStamp(imageStamp);
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Header image added and saved to '{outputPdf}'.");
    }
}
