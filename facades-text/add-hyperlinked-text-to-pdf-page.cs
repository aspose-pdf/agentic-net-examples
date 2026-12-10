// Add Hyperlinked Text to a Specific PDF Page
//
// Demonstrates how to bind a PDF, place formatted text on page 38, and overlay a clickable web link
// using Aspose.Pdf facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string hyperlinkUrl = "https://example.com";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine the real page count so we can safely clamp to page 38
        var fileInfo = new PdfFileInfo(inputPath);
        int totalPages = fileInfo.NumberOfPages;
        fileInfo.Close();
        int linkPage = Math.Min(38, totalPages);

        // ------------------------------------------------------------
        // 1. Add the visible text using PdfFileMend
        // ------------------------------------------------------------
        var mend = new PdfFileMend();
        mend.BindPdf(inputPath);
        // FormattedText constructor: (text, color, fontStyle, encoding, embed, size)
        var ft = new FormattedText(
            "Visit Example",
            System.Drawing.Color.Blue,                     // System.Drawing.Color (fully qualified)
            FontStyle.Helvetica,                           // Aspose.Pdf.Facades.FontStyle enum
            EncodingType.Winansi,
            false,
            12);
        // Add the text at the required coordinates on the chosen page
        mend.AddText(ft, linkPage, 200, 200);
        // Save the intermediate result (we will overwrite it later)
        mend.Save(outputPath);
        mend.Close();

        // ------------------------------------------------------------
        // 2. Overlay a web link annotation on the text
        // ------------------------------------------------------------
        var editor = new PdfContentEditor();
        editor.BindPdf(outputPath);
        // Approximate the rectangle that covers the text. Width/height are heuristics.
        var linkRect = new System.Drawing.Rectangle(200, 190, 100, 20); // x, y, width, height (System.Drawing.Rectangle fully qualified)
        editor.CreateWebLink(linkRect, hyperlinkUrl, linkPage, System.Drawing.Color.Blue);
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"PDF saved with hyperlink at page {linkPage} (output: '{outputPath}').");
    }
}
