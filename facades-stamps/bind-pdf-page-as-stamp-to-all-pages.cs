// Bind PDF Page as Stamp and Apply to All Pages
//
// Demonstrates using Aspose.Pdf.Facades.Stamp to bind the first page of a source PDF and apply it
// as a stamp to every page of a target PDF, then saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string stampSourcePath = "stampSource.pdf"; // PDF whose first page will be used as the stamp
        const string targetPdfPath   = "target.pdf";      // PDF to receive the stamp
        const string outputPath      = "boundPage1.pdf";

        if (!File.Exists(stampSourcePath))
        {
            Console.Error.WriteLine($"Stamp source not found: {stampSourcePath}");
            return;
        }
        if (!File.Exists(targetPdfPath))
        {
            Console.Error.WriteLine($"Target PDF not found: {targetPdfPath}");
            return;
        }

        // Prepare the stamp – bind the first page of the source PDF
        // Stamp does NOT implement IDisposable, so do NOT use a using statement
        Stamp stamp = new Stamp();
        // Bind the source PDF and specify the page number (1‑based) to use as the stamp content
        stamp.BindPdf(stampSourcePath, 1);
        // By default the stamp is placed in front of existing content; set to false if you need a background stamp
        stamp.IsBackground = false;
        // No need to set Pages – when Pages is null the stamp is applied to every page of the target PDF

        // Apply the stamp to the target PDF
        // PdfFileStamp also does NOT implement IDisposable, so instantiate it directly
        PdfFileStamp fileStamp = new PdfFileStamp();
        fileStamp.BindPdf(targetPdfPath);
        fileStamp.AddStamp(stamp); // AddStamp accepts a single Stamp instance
        fileStamp.Save(outputPath);

        Console.WriteLine($"Stamp applied to all pages. Output saved as '{outputPath}'.");
    }
}
