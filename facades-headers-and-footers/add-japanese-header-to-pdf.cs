// Add Japanese Header to PDF using PdfFileStamp
//
// Demonstrates loading a PDF with PdfFileStamp, creating a FormattedText header containing Japanese
// characters, adding it with a top margin, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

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

        // Create formatted header text with Japanese characters.
        // FormattedText is immutable; all styling must be supplied via its constructor.
        var header = new FormattedText(
            "機密",                     // text
            Color.Black,                // text colour (System.Drawing.Color)
            "MS Gothic",               // font name that supports Japanese glyphs
            EncodingType.Winansi,       // encoding
            false,                      // embed the font (false = use system font)
            12f);                       // font size

        // Bind the PDF, add the header with a top margin of 10 points, and save.
        using (var stamp = new PdfFileStamp())
        {
            stamp.BindPdf(inputPath);
            stamp.AddHeader(header, 10f); // top margin = 10 points
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Header added and saved to '{outputPath}'.");
    }
}
