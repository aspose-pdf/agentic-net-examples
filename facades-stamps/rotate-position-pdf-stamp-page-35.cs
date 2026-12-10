// Rotate and Position a PDF Stamp on a Specific Page
//
// Shows how to load a PDF, create a stamp from a page, set its origin, rotate it 120°, apply it
// only to page 35, and save the stamped document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Create and configure a Stamp object.
        //    All positioning, rotation and page‑selection members are
        //    defined on Aspose.Pdf.Facades.Stamp, NOT on PdfFileStamp.
        // ------------------------------------------------------------
        var stamp = new Stamp();
        // Bind a source page that will be used as the visual stamp.
        // Here we reuse the first page of the same document, but any
        // PDF page (or an image via BindImage) could be used.
        stamp.BindPdf(inputPath, 1);
        // Position the lower‑left corner of the stamp at (200,200).
        stamp.SetOrigin(200, 200);
        // Rotate the stamp 120 degrees.  Use the Rotation property –
        // the older SetRotation method does not exist.
        stamp.Rotation = 120;
        // Apply the stamp only to page 35 of the target document.
        stamp.Pages = new[] { 35 };
        // Place the stamp in front of existing content (false = foreground).
        stamp.IsBackground = false;

        // ------------------------------------------------------------
        // 2. Apply the configured stamp to the target PDF using PdfFileStamp.
        // ------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp); // AddStamp expects a single Stamp instance.
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
