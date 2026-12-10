// Apply Page Stamp to Selected PDF Pages
//
// Demonstrates using Aspose.Pdf.Facades.Stamp with PdfFileStamp to bind a stamp page from another
// PDF and apply it to specific pages (2, 4, 6) of a target PDF, then saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string stampSourcePath = "stampSource.pdf"; // PDF containing the stamp page
        const string inputPdfPath    = "input.pdf";       // PDF to be stamped
        const string outputPdfPath   = "textSelected.pdf";

        if (!File.Exists(stampSourcePath))
        {
            Console.Error.WriteLine($"Stamp source not found: {stampSourcePath}");
            return;
        }
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Pages of the input PDF where the stamp will be placed
        int[] targetPages = new[] { 2, 4, 6 };

        // ------------------------------------------------------------
        // Build the Facades stamp (a page taken from another PDF)
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the source PDF and the page number to be used as the stamp (first page)
        stamp.BindPdf(stampSourcePath, 1);
        // Specify the target pages that should receive the stamp
        stamp.Pages = targetPages;
        // Place the stamp in front of existing content (false = foreground)
        stamp.IsBackground = false;
        // Optional: set explicit position – omitted here to keep default (lower‑left corner)
        // stamp.SetOrigin(0, 0);

        // ------------------------------------------------------------
        // Apply the stamp to the input PDF using PdfFileStamp
        // ------------------------------------------------------------
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdfPath);   // PDF that will receive the stamp
            pdfStamp.AddStamp(stamp);          // Add the prepared stamp (single argument)
            pdfStamp.Save(outputPdfPath);      // Write the result
        }

        Console.WriteLine($"Stamp applied successfully. Output saved to '{outputPdfPath}'.");
    }
}
