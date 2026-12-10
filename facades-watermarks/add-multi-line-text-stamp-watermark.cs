// Add Multi-Line Text Stamp Watermark to PDF
//
// Demonstrates loading a PDF with PdfFileStamp, creating a multi-line FormattedText stamp, adding
// extra lines via AddNewLineText, and saving the watermarked document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "watermarked.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Build the multi‑line formatted text.  The first line is supplied in the constructor;
        // additional lines are added via AddNewLineText.
        var formatted = new FormattedText(
            "Confidential",
            System.Drawing.Color.Red,                     // fully‑qualified colour
            Aspose.Pdf.Facades.FontStyle.HelveticaBold,   // fully‑qualified FontStyle enum
            EncodingType.Winansi,
            false,
            36f);
        formatted.AddNewLineText("Do Not Distribute");
        formatted.AddNewLineText("Authorized Personnel Only");

        // Bind the source PDF.
        var fileStamp = new PdfFileStamp();
        fileStamp.BindPdf(inputPdf);

        // Create a Stamp facade, bind the formatted text, and set visual properties.
        var stamp = new Stamp();
        stamp.BindLogo(formatted);
        stamp.SetOrigin(100, 400);          // Position of the watermark (adjust as needed)
        stamp.Rotation = 45;                // Rotate 45 degrees
        stamp.Opacity = 0.5f;               // 50% transparent
        stamp.IsBackground = true;          // Draw behind existing content (set false to draw on top)

        // Add the stamp to the PDF and save.
        fileStamp.AddStamp(stamp);
        fileStamp.Save(outputPdf);
        fileStamp.Close();

        Console.WriteLine($"Watermarked PDF saved to '{outputPdf}'.");
    }
}
