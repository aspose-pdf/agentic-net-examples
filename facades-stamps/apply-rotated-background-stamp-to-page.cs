// Apply Rotated Background Stamp to Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, create a Stamp bound to a PDF page, set its origin,
// rotate it 45°, mark it as background, apply it only to page 42, and save the stamped document.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Create a Facades Stamp and configure all required options.
        // ------------------------------------------------------------
        // The Stamp object carries the visual content (image, text, another PDF page)
        // and all positioning/rotation/background information.
        // Here we bind the first page of the same PDF as the stamp content –
        // replace this with BindImage, BindText, etc., as needed.
        Stamp stamp = new Stamp();
        stamp.BindPdf(inputPath, 1);          // source content for the stamp
        stamp.IsBackground = true;            // place stamp behind existing page content
        stamp.Pages = new[] { 42 };            // apply only to page 42
        stamp.SetOrigin(100, 100);            // X‑Y origin of the stamp
        stamp.Rotation = 45f;                 // rotate 45 degrees (degrees)

        // ------------------------------------------------------------
        // 2. Apply the stamp to the target PDF using PdfFileStamp.
        // ------------------------------------------------------------
        using (PdfFileStamp pdfFileStamp = new PdfFileStamp())
        {
            pdfFileStamp.BindPdf(inputPath); // the PDF that will receive the stamp
            pdfFileStamp.AddStamp(stamp);    // single‑argument method – the only way to add a stamp
            pdfFileStamp.Save(outputPath);   // write the result
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
