// Add Gray Helvetica Footer to PDF using PdfFileStamp
//
// Demonstrates loading a PDF with PdfFileStamp, creating a gray Helvetica footer via FormattedText
// with a 10‑point bottom margin, and saving the result.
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

        // PdfFileStamp does NOT implement IDisposable, so we manage it manually.
        var stamp = new PdfFileStamp();
        stamp.BindPdf(inputPath);

        // FormattedText is immutable – all styling must be supplied via the constructor.
        // Parameters: (text, textColor, fontName, encoding, embed, fontSize)
        var footerText = new FormattedText(
            "Confidential – Footer Text",
            Color.Gray,               // System.Drawing.Color
            "Helvetica",            // font name from built‑in repository
            EncodingType.Winansi,
            false,                    // do not embed the font
            12);                      // font size in points

        // Add the footer with a bottom margin of 10 points.
        stamp.AddFooter(footerText, 10);

        // Save and release resources.
        stamp.Save(outputPath);
        stamp.Close();

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
