// Add Formatted Text to PDF Using PdfFileMend
//
// Shows how to bind an existing PDF with PdfFileMend, create a FormattedText object, place "Hello
// World" at (100,100) on page one, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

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

        // Create a PdfFileMend instance (does not implement IDisposable)
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF
        mend.BindPdf(inputPath);

        // Prepare formatted text – color, font, encoding and size
        FormattedText ft = new FormattedText(
            "Hello World",
            Color.Black,               // text colour
            "Arial",                  // font name (must be installed or in the repository)
            EncodingType.Winansi,
            false,                     // isBold
            12f);                      // font size

        // Add the text to page 1. The AddText overload expects a rectangle (llx, lly, urx, ury).
        // Here we place the lower‑left corner at (100,100) and give a modest rectangle width/height.
        mend.AddText(ft, 1, 100f, 100f, 200f, 120f);

        // Save the modified PDF
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
