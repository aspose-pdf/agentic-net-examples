// Add Gray Footer to PDF Using PdfFileStamp
//
// Demonstrates how to bind a PDF with PdfFileStamp, create a gray "Internal Use Only" footer using
// FormattedText, and save the stamped document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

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

        // Bind the source PDF to the stamp object.
        var stamp = new PdfFileStamp();
        stamp.BindPdf(inputPath);

        // Create a formatted text footer: gray Helvetica, 12pt, centered, 12 points from bottom.
        var footer = new FormattedText(
            "Internal Use Only",
            System.Drawing.Color.Gray,          // fully‑qualified System.Drawing.Color
            FontStyle.Helvetica,                // Aspose.Pdf.Facades.FontStyle (unambiguous because we didn't import System.Drawing.FontStyle)
            EncodingType.Winansi,
            false,
            12);

        // Add the footer with a bottom margin of 12 points.
        stamp.AddFooter(footer, 12f);

        // Save the modified PDF.
        stamp.Save(outputPath);
        stamp.Close();

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
