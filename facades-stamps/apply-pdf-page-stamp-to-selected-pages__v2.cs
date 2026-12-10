// Apply PDF Page as Stamp to Selected Pages
//
// Demonstrates creating a stamp from page 2 of a PDF and applying it to pages 3, 5, and 7, then
// saving the result as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";
        const string outputPdfPath = "boundPage2Sel.pdf";

        if (!File.Exists(sourcePdfPath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePdfPath}");
            return;
        }

        try
        {
            // -----------------------------------------------------------------
            // 1. Build a Facades.Stamp that uses page 2 of the source PDF as the
            //    stamp content.
            // -----------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindPdf(sourcePdfPath, 2);          // bind page 2 as stamp source
            stamp.Pages = new[] { 3, 5, 7 };          // target pages that receive the stamp
            stamp.IsBackground = false;               // optional – place stamp in front

            // -----------------------------------------------------------------
            // 2. Apply the stamp to the same PDF (or another PDF) using PdfFileStamp.
            // -----------------------------------------------------------------
            using (var pdfFileStamp = new PdfFileStamp())
            {
                // Bind the PDF that will receive the stamp.
                pdfFileStamp.BindPdf(sourcePdfPath);

                // Add the prepared stamp – AddStamp expects a single Aspose.Pdf.Facades.Stamp.
                pdfFileStamp.AddStamp(stamp);

                // Save the result.
                pdfFileStamp.Save(outputPdfPath);
            }

            Console.WriteLine($"Stamp applied and saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
