// Rotate and Apply Background Stamp to Specific PDF Page
//
// Shows how to load a PDF, bind a stamp file, set it as a background, rotate it 180°, apply it only
// to page 36, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampFile = "stamp.pdf";   // can be an image or PDF used as stamp
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampFile))
        {
            Console.Error.WriteLine($"Stamp file not found: {stampFile}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Build a Facades.Stamp and configure its behaviour.
            // ------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            // Use the first page of the stamp file (PDF, image, etc.)
            stamp.BindPdf(stampFile, 1);
            // Place the stamp behind the existing page content
            stamp.IsBackground = true;
            // Rotate the stamp 180 degrees
            stamp.Rotation = 180;
            // Apply the stamp only to page 36 (Aspose.Pdf uses 1‑based indexing)
            stamp.Pages = new[] { 36 };

            // ------------------------------------------------------------
            // 2. Apply the configured stamp to the target PDF.
            // ------------------------------------------------------------
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPdf);
                pdfStamp.AddStamp(stamp);   // AddStamp accepts a single Stamp instance
                pdfStamp.Save(outputPdf);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
