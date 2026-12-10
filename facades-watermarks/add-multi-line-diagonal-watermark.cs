// Add Multi-Line Diagonal Watermark Using PdfFileStamp
//
// Shows how to load a PDF with PdfFileStamp, create a multi-line formatted text stamp, set it as a
// semi-transparent diagonal background watermark, and save the watermarked PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileStamp, Stamp, FormattedText, FontStyle, EncodingType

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

        // Bind the source PDF to PdfFileStamp (no need to create a Document first)
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // Build a multi‑line FormattedText. A newline character works for FormattedText as well.
            var formatted = new FormattedText(
                "Confidential\nDo Not Distribute",
                System.Drawing.Color.Gray,                     // fully‑qualified System.Drawing.Color
                FontStyle.HelveticaBold,                       // Aspose.Pdf.Facades.FontStyle (no conflict)
                EncodingType.Winansi,
                false,
                48);

            // Create a Facade Stamp and bind the formatted text to it.
            var stamp = new Stamp();
            stamp.BindLogo(formatted);

            // Positioning – centre of the page is approximated by setting the origin to (0,0)
            // and marking the stamp as background; the rotation will make it appear diagonal.
            stamp.IsBackground = true;          // place behind existing content
            stamp.Opacity = 0.3f;               // semi‑transparent
            stamp.Rotation = 45f;               // diagonal watermark (degrees)
            stamp.SetOrigin(0, 0);              // origin at page centre (handled by background flag)

            // Apply the stamp to all pages.
            pdfStamp.AddStamp(stamp);

            // Save the result.
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
