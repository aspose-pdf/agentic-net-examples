// Apply 200x200 Stamp to PDF Page 35
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileStamp to bind a PDF page as a stamp, set its
// size to 200 × 200 points, apply it only to page 35, and save the modified document.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // Build a Stamp object – this is where all positioning and
        // sizing information lives.  PdfFileStamp itself does NOT have
        // SetPageNumber or SetStampSize members.
        // ------------------------------------------------------------
        var stamp = new Aspose.Pdf.Facades.Stamp();

        // Use page 35 of the source PDF as the stamp content.  If you
        // prefer an image or another PDF, call BindImage or BindPdf
        // with the appropriate file/path.
        stamp.BindPdf(inputPath, 35);

        // Apply the stamp only to page 35 of the target document.
        stamp.Pages = new[] { 35 };

        // Position the lower‑left corner of the stamp.  (0,0) places it
        // at the bottom‑left of the page – adjust as needed.
        stamp.SetOrigin(0, 0);

        // Set the visual size of the stamp to 200 × 200 points.
        stamp.SetImageSize(200, 200);

        // ------------------------------------------------------------
        // Apply the configured stamp to the PDF via PdfFileStamp.
        // ------------------------------------------------------------
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp);   // single‑argument overload
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp applied to page 35 and saved to '{outputPath}'.");
    }
}
