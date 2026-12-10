// Add Stamp to Specific PDF Page at Origin (0,0)
//
// Shows how to load a PDF with PdfFileStamp, create a Stamp bound to the same page, set its origin
// to (0,0), mark it as foreground, apply it only to page 41, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int targetPage = 41; // 1‑based page index

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a Stamp that will be placed on the target page.
        // Here we bind the same page from the source PDF as the stamp content.
        // This results in a no‑op visual change but demonstrates the required API usage.
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, targetPage);   // source PDF + page to use as stamp content
        stamp.SetOrigin(0, 0);                  // position of the stamp (lower‑left corner)
        stamp.IsBackground = false;            // place stamp over existing content
        stamp.Pages = new[] { targetPage };     // apply only to page 41

        // Apply the stamp to the document.
        using (var pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPath);   // document to be stamped
            pdfFileStamp.AddStamp(stamp);       // single‑argument AddStamp call
            pdfFileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
