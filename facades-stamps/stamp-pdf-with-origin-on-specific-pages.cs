// Stamp PDF with Origin on Specific Pages
//
// Demonstrates how to create a stamp from a PDF page, set its origin coordinates, apply it to
// selected pages of another PDF, and save the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPdfPath = "target.pdf";   // PDF to be stamped
        const string stampPdfPath  = "stamp.pdf";    // PDF used as the stamp (single‑page)
        const string outputPdfPath = "origin.pdf";   // Resulting PDF

        // Verify input files exist
        if (!File.Exists(targetPdfPath))
        {
            Console.Error.WriteLine($"Target PDF not found: {targetPdfPath}");
            return;
        }
        if (!File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdfPath}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Build a Stamp object – this holds all information about the
            //    stamp itself (source page, position, target pages, etc.).
            // ------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            // Bind the first page of the stamp PDF (page numbers are 1‑based).
            stamp.BindPdf(stampPdfPath, 1);
            // Set the origin point (X = 150, Y = 250) on the target pages.
            stamp.SetOrigin(150, 250);
            // Specify the pages of the target document that will receive the stamp.
            stamp.Pages = new[] { 2, 4, 6 };
            // Place the stamp in front of existing content (false = foreground).
            stamp.IsBackground = false;

            // ------------------------------------------------------------
            // 2. Apply the configured stamp to the target PDF using PdfFileStamp.
            // ------------------------------------------------------------
            using (var fileStamp = new PdfFileStamp())
            {
                fileStamp.BindPdf(targetPdfPath);
                fileStamp.AddStamp(stamp);   // single‑argument overload
                fileStamp.Save(outputPdfPath);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
