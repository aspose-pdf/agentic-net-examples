// Apply PDF Page Stamp to Selected Pages
//
// Shows how to bind a page from a separate PDF as a stamp, set its origin, apply it to specific
// pages of a source PDF, and save the stamped document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";      // PDF to be stamped
        const string stampPdf  = "stampPage.pdf";   // PDF containing the page used as stamp
        const string outputPdf = "textOriginSel.pdf";

        if (!File.Exists(sourcePdf) || !File.Exists(stampPdf))
        {
            Console.Error.WriteLine("Required files not found.");
            return;
        }

        // Pages of the source PDF where the stamp will be applied
        int[] targetPages = { 1, 3, 5 }; // example selection

        // Page number in the stamp PDF to use as the stamp (first page)
        const int stampPageNumber = 1;

        // ------------------------------------------------------------
        // Configure the stamp (position, source page, target pages, etc.)
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(stampPdf, stampPageNumber);   // bind the page that will be used as the stamp
        stamp.SetOrigin(250, 350);                  // set the lower‑left corner of the stamp
        stamp.Pages = targetPages;                  // pages of the source PDF that receive the stamp
        stamp.IsBackground = false;                // false = stamp on top of existing content
        // ------------------------------------------------------------

        // Apply the stamp to the source PDF
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(sourcePdf);   // bind the PDF that will receive the stamp
            pdfStamp.AddStamp(stamp);       // the only method that applies a stamp
            pdfStamp.Save(outputPdf);       // save the stamped document
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
