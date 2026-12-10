// Stamp Specific Pages of a PDF
//
// Demonstrates how to load a PDF, configure a stamp to apply only to pages 7‑10, and save the
// stamped document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";   // PDF to be stamped
        const string stampPdf = "stamp.pdf";   // PDF (or image) used as the stamp
        const string outputPdf = "output.pdf"; // Resulting PDF

        // Verify that required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPdf))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdf}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Create a Stamp object and configure it (pages, position, etc.)
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the stamp content – here we bind page 1 of the stamp PDF.
        stamp.BindPdf(stampPdf, 1);
        // Pages of the target PDF that will receive the stamp
        stamp.Pages = new int[] { 7, 8, 9, 10 };
        // Optional settings (position, opacity, background)
        stamp.SetOrigin(0, 0);          // lower‑left corner of the page
        stamp.IsBackground = false;    // false = stamp appears on top of content
        stamp.Opacity = 1.0f;           // fully opaque

        // ------------------------------------------------------------
        // 2. Apply the configured stamp to the target PDF using PdfFileStamp
        // ------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPdf);   // bind the PDF that will be stamped
            fileStamp.AddStamp(stamp);     // the ONLY method that applies a stamp
            fileStamp.Save(outputPdf);     // write the result
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
