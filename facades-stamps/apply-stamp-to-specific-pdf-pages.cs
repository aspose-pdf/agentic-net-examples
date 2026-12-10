// Apply Stamp to Specific PDF Pages Using PdfFileStamp
//
// Demonstrates loading a source PDF, configuring a Stamp to affect pages 1, 2, and 3, applying it
// with PdfFileStamp, and saving the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";      // source PDF
        const string stampPdf   = "stamp.pdf";      // PDF file used as stamp (single‑page PDF)
        const string outputPdf  = "stamped_output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPdf))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdf}");
            return;
        }

        try
        {
            // -----------------------------------------------------------------
            // 1. Prepare the stamp (Aspose.Pdf.Facades.Stamp)
            // -----------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            // Bind the PDF that contains the stamp graphics. The second argument
            // is the page number inside the stamp PDF to use (most often 1).
            stamp.BindPdf(stampPdf, 1);
            // Apply the stamp only to pages 1, 2 and 3 of the target document.
            stamp.Pages = new int[] { 1, 2, 3 };
            // Optional: place the stamp in front of existing content (false = front).
            stamp.IsBackground = false;
            // Optional: set position, opacity, rotation, etc.
            // stamp.SetOrigin(100, 200);
            // stamp.Opacity = 0.8F;

            // -----------------------------------------------------------------
            // 2. Apply the stamp to the target PDF using PdfFileStamp
            // -----------------------------------------------------------------
            var pdfStamp = new PdfFileStamp();
            pdfStamp.BindPdf(inputPdf);
            pdfStamp.AddStamp(stamp);   // AddStamp expects a Stamp object, not a file path
            pdfStamp.Save(outputPdf);
            pdfStamp.Close();

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
