// Add PDF Page Stamp to All Pages at Specified Position
//
// Demonstrates using Aspose.Pdf.Facades.Stamp to bind a page from a source PDF, set its origin to
// (200,300), and apply it as a foreground stamp to every page of a target PDF, then saving the
// result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";   // PDF containing the page to use as a stamp
        const string targetPdf = "input.pdf";    // PDF to which the stamp will be applied
        const string outputPdf = "textOrigin.pdf";

        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdf}");
            return;
        }
        if (!File.Exists(targetPdf))
        {
            Console.Error.WriteLine($"Target PDF not found: {targetPdf}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Configure the stamp (Aspose.Pdf.Facades.Stamp)
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the first page of the source PDF as the stamp content
        stamp.BindPdf(sourcePdf, 1);
        // Position the stamp on each page of the target PDF
        stamp.SetOrigin(200, 300);
        // Apply to all pages – leaving Pages null uses the default (all pages)
        stamp.IsBackground = false; // foreground (over existing content)

        // ------------------------------------------------------------
        // 2. Apply the stamp to the target PDF using PdfFileStamp
        // ------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            // Bind the PDF that will receive the stamp
            fileStamp.BindPdf(targetPdf);
            // Add the prepared stamp (single‑argument overload)
            fileStamp.AddStamp(stamp);
            // Save the stamped document
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
