// Apply Multi-Line Watermark to Even Pages Using PdfFileStamp
//
// Demonstrates loading a PDF, creating a multi-line formatted text stamp, restricting it to even-
// numbered pages, and saving the watermarked document using Aspose.Pdf.Facades.PdfFileStamp.
//
// Aspose.PDF for .NET 26.11.0 example (Facades watermarks), compile-tested before publishing.

using System;
using System.IO;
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

        // Get total page count via Document.
        int pageCount;
        using (var doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Build a multi‑line formatted text for the watermark.
        var formatted = new FormattedText(
            "Confidential",
            System.Drawing.Color.Gray,                     // System.Drawing.Color must be fully qualified
            Aspose.Pdf.Facades.FontStyle.Helvetica,        // Fully qualify FontStyle to avoid ambiguity
            EncodingType.Winansi,
            false,
            24f);
        formatted.AddNewLineText("Do not copy");

        // Configure the Facade stamp.
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindLogo(formatted);          // bind the text as a logo (watermark)
        stamp.Opacity = 0.3f;               // semi‑transparent
        stamp.IsBackground = false;        // place on top of existing content
        stamp.SetOrigin(200f, 400f);        // centre positioning (adjust as needed)

        // Restrict the stamp to even‑numbered pages.
        var evenPages = new int[pageCount / 2];
        int idx = 0;
        for (int p = 2; p <= pageCount; p += 2)
            evenPages[idx++] = p;
        stamp.Pages = evenPages;

        // Apply the stamp using PdfFileStamp.
        using (var fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
