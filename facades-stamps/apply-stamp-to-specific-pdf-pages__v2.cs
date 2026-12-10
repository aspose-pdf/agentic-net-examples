// Apply Stamp to Specific PDF Pages
//
// Shows how to load a PDF, configure a Stamp facade for pages 16‑20, apply it with PdfFileStamp,
// and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string stampPdfPath = "stamp.pdf";
        const string outputPdfPath = "stamped_output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdfPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Build a Facade Stamp and configure its behaviour.
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the source PDF that contains the stamp graphics. Use page 1 of that PDF.
        stamp.BindPdf(stampPdfPath, 1);
        // Define the target pages (1‑based) that should receive the stamp.
        stamp.Pages = new[] { 16, 17, 18, 19, 20 };
        // Optional visual settings – adjust as needed.
        stamp.SetOrigin(0, 0);          // position on the page
        stamp.IsBackground = false;    // false = stamp on top of existing content
        stamp.Opacity = 1.0F;           // fully opaque
        stamp.Rotation = 0;            // no rotation

        // ------------------------------------------------------------
        // 2. Apply the configured stamp to the target PDF.
        // ------------------------------------------------------------
        var pdfStamp = new PdfFileStamp();
        pdfStamp.BindPdf(inputPdfPath);
        pdfStamp.AddStamp(stamp);      // the only method that applies a stamp
        pdfStamp.Save(outputPdfPath);
        pdfStamp.Close();

        Console.WriteLine($"Stamp applied to pages 16‑20 and saved as '{outputPdfPath}'.");
    }
}
