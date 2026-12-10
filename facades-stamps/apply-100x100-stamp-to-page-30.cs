// Apply a 100x100 Stamp to Page 30 of a PDF
//
// Shows how to load a PDF, configure a 100 × 100 point stamp from another PDF, apply it only to
// page 30, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";               // PDF to be stamped
        const string stampSourcePath = "stamp_source.pdf"; // PDF that provides the stamp content (single‑page PDF)
        const string outputPath = "stamped_output.pdf";

        // Validate files
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampSourcePath))
        {
            Console.Error.WriteLine($"Stamp source file not found: {stampSourcePath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Configure the Stamp object (the content that will be placed on the
        //    target PDF). The Stamp class is the only object that carries size,
        //    position, page selection, opacity, etc.
        // ---------------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind the first page of the stamp source PDF as the stamp content.
        stamp.BindPdf(stampSourcePath, 1);
        // Set the desired size of the stamp (100 x 100 points).
        stamp.SetImageSize(100, 100);
        // Position – (0,0) is the lower‑left corner of the page. Adjust if needed.
        // stamp.SetOrigin(50, 750); // example alternative position
        // Apply the stamp only to page 30 of the target document.
        stamp.Pages = new[] { 30 };
        // Optional: place the stamp in front of existing content (false = in front).
        stamp.IsBackground = false;
        // Optional: set opacity (1.0 = fully opaque).
        stamp.Opacity = 1.0F;

        // ---------------------------------------------------------------------
        // 2. Use PdfFileStamp to apply the configured Stamp to the target PDF.
        // ---------------------------------------------------------------------
        using (var pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPath);
            pdfFileStamp.AddStamp(stamp); // AddStamp takes a single Stamp argument
            pdfFileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp applied to page 30 and saved as '{outputPath}'.");
    }
}
