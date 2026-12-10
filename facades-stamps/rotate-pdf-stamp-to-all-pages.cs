// Rotate and Apply PDF Stamp to All Pages
//
// Demonstrates creating a stamp from a source PDF page, rotating it 60°, and applying it to every
// page of another PDF using PdfFileStamp.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";   // PDF page that will be used as the stamp
        const string targetPdfPath = "input.pdf";    // PDF to which the stamp will be applied
        const string outputPdfPath = "textRotated.pdf";

        // Verify files exist
        if (!File.Exists(sourcePdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdfPath}");
            return;
        }
        if (!File.Exists(targetPdfPath))
        {
            Console.Error.WriteLine($"Target PDF not found: {targetPdfPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Build a Stamp object that represents the content to stamp.
        // ------------------------------------------------------------
        var stamp = new Stamp();                     // Aspose.Pdf.Facades.Stamp
        stamp.BindPdf(sourcePdfPath, 1);             // use page 1 of source.pdf as the stamp content
        stamp.Rotation = 60;                         // rotate the stamp 60 degrees
        // By default the stamp is applied to all pages of the target PDF.
        // If you need a subset, assign an int[] to stamp.Pages.

        // ------------------------------------------------------------
        // 2. Apply the stamp to the target PDF using PdfFileStamp.
        // ------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(targetPdfPath);        // document that will receive the stamp
            fileStamp.AddStamp(stamp);               // AddStamp expects a single Stamp instance
            fileStamp.Save(outputPdfPath);           // write the result
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPdfPath}'.");
    }
}
