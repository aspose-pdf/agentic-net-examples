// Apply Foreground Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, configuring a Stamp with IsBackground set to false and zero rotation,
// applying it only to page 39, and saving the modified document.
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
        // 1. Create and configure a Facades.Stamp. All stamp‑related
        //    settings (IsBackground, Rotation, target pages, etc.) are
        //    properties of this object, NOT of PdfFileStamp.
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind some content to the stamp. Here we reuse the first page of
        // the source PDF as the stamp content – any image, text, or PDF
        // page could be bound instead.
        stamp.BindPdf(inputPath, 1);
        stamp.IsBackground = false;   // foreground (visible on top of content)
        stamp.Rotation = 0;           // no rotation
        stamp.Pages = new[] { 39 };   // apply only to page 39 (1‑based index)

        // ------------------------------------------------------------
        // 2. Apply the stamp to the target document using PdfFileStamp.
        // ------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp);   // AddStamp accepts a single Stamp instance
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
