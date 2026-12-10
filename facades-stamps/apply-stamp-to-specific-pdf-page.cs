// Apply Stamp to Specific PDF Page
//
// Loads a PDF, creates a stamp from the first page, positions it at (100,200) on page 6, and saves
// the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a Stamp object that carries all positioning and page‑selection information.
        // Here we bind the first page of the same PDF as the stamp content – you can bind any
        // PDF page, image or logo as required.
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindPdf(inputPath, 1);          // source content for the stamp
        stamp.SetOrigin(100, 200);            // (X, Y) position on the target page
        stamp.Pages = new[] { 6 };            // apply only to page 6 (1‑based index)
        stamp.IsBackground = false;          // place stamp in front of existing content

        // Use PdfFileStamp to apply the configured Stamp to the document.
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);    // target PDF to be stamped
            fileStamp.AddStamp(stamp);        // AddStamp accepts exactly one Stamp instance
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
