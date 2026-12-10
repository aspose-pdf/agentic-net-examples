// Apply Multi‑Line Text Stamp to Odd Pages of a PDF
//
// Demonstrates loading a PDF, creating a multi‑line formatted text stamp, and applying it only to
// odd‑numbered pages using Aspose.Pdf.Facades, then saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades watermarks), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Get total page count
        int pageCount;
        using (var doc = new Aspose.Pdf.Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Build the list of odd‑numbered pages (1‑based indexing)
        int[] oddPages = Enumerable.Range(1, pageCount)
                                   .Where(p => p % 2 == 1)
                                   .ToArray();

        // Create the formatted text for the watermark (multi‑line)
        var ft = new Aspose.Pdf.Facades.FormattedText(
            "Confidential",
            System.Drawing.Color.Gray,                     // System.Drawing.Color required
            Aspose.Pdf.Facades.FontStyle.Helvetica,        // Facade FontStyle enum
            Aspose.Pdf.Facades.EncodingType.Winansi,
            false,
            36f);
        ft.AddNewLineText("Do Not Distribute");

        // Configure a Facade Stamp – this carries all visual settings
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindLogo(ft);                 // bind the formatted text (BindLogo for text in Facade Stamp)
        stamp.SetOrigin(0f, 0f);            // origin (0,0) – adjust as needed
        stamp.Rotation = 45;                // rotate 45 degrees
        stamp.Opacity = 0.5f;                // 50% opacity
        stamp.IsBackground = false;         // place on top of existing content
        stamp.Pages = oddPages;              // apply only to odd pages

        // Apply the stamp to the PDF
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
