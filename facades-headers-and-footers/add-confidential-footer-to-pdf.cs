// Add Black Confidential Footer to PDF using PdfFileStamp
//
// Demonstrates binding a PDF with PdfFileStamp, creating a black "Company Confidential" footer via
// FormattedText with a 20‑point bottom margin, and saving the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // FormattedText, FontStyle, EncodingType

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

        // PdfFileStamp does not implement IDisposable – do NOT wrap in using
        var stamp = new PdfFileStamp();
        stamp.BindPdf(inputPath);

        // Build the footer using the FormattedText constructor (no mutable properties)
        var footer = new FormattedText(
            "Company Confidential",                // text
            System.Drawing.Color.Black,              // text colour (System.Drawing.Color to avoid ambiguity)
            FontStyle.Helvetica,                     // built‑in font style (or a font name string)
            EncodingType.Winansi,                    // encoding
            false,                                    // embed flag
            12);                                      // font size (points)

        // Add the footer with a bottom margin of 20 points
        stamp.AddFooter(footer, 20f);

        // Save the modified PDF and release resources
        stamp.Save(outputPath);
        stamp.Close();

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
