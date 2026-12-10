// Add Bold Formatted Text to a Specific PDF Page
//
// Demonstrates how to bind an existing PDF with PdfFileMend, create a bold FormattedText object,
// place it on page five at coordinates (250,250), and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;                     // for Color
using Aspose.Pdf.Facades;               // PdfFileMend
using Aspose.Pdf.Text;                  // FormattedText, EncodingType

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileMend does NOT implement IDisposable – do NOT wrap in using
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF document
        mend.BindPdf(inputPath);

        // Create formatted (bold) text. Use a bold font name (e.g., "Arial-BoldMT").
        // The FormattedText constructor requires:
        //   text, colour (System.Drawing.Color), font name, encoding, embed flag, font size.
        FormattedText boldText = new FormattedText(
            "Sample Bold",
            Color.Black,
            "Arial-BoldMT",          // bold variant of Arial (adjust if not installed)
            EncodingType.Winansi,
            false,
            12f);

        // Add the formatted text to page 5 at (250,250).
        // AddText overload expects a rectangle (llx, lly, urx, ury).
        // We'll give a small rectangle that starts at (250,250) and extends a bit to the right/top.
        mend.AddText(boldText, 5, 250f, 250f, 350f, 260f);

        // Save the modified PDF to a new file
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
