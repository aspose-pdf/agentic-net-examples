// Apply a Rotated Foreground Stamp to a Specific PDF Page
//
// Demonstrates loading a PDF with PdfFileStamp, configuring a Stamp to be foreground, rotating it
// 270° and applying it only to page 9, then saving the stamped PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // Build a Stamp object – this is where all stamp‑related
        // settings (background/foreground, rotation, target pages, etc.)
        // are configured. PdfFileStamp itself does NOT expose these
        // members.
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // If you want to use a PDF page or an image as the stamp content,
        // bind it here, e.g.:
        // stamp.BindPdf("stampSource.pdf", 1);
        // stamp.BindImage("stamp.png");
        // For this example we just create an empty placeholder.
        stamp.SetOrigin(0, 0);          // position (lower‑left corner)
        stamp.Rotation = 270;           // rotate the stamp 270°
        stamp.IsBackground = false;    // foreground (over existing content)
        stamp.Pages = new[] { 9 };      // apply only to page 9 (1‑based)

        // ------------------------------------------------------------
        // Apply the stamp to the target PDF.
        // ------------------------------------------------------------
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(stamp);   // single‑argument overload
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
