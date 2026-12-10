// Add Formatted Text to Specific PDF Page using PdfFileMend
//
// Demonstrates binding a PDF, creating formatted text, placing it on page four at coordinates
// (200,200), and saving the modified document with Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;               // System.Drawing.Color for text color
using Aspose.Pdf.Facades;          // PdfFileMend and FormattedText are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string customText = "Custom formatted text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileMend does not implement IDisposable; instantiate directly.
        PdfFileMend mend = new PdfFileMend();

        // Bind the source PDF.
        mend.BindPdf(inputPath);

        // Create FormattedText using System.Drawing.Color (not Aspose.Pdf.Color) and the Facades class.
        FormattedText formatted = new FormattedText(
            customText,
            Color.Black,               // System.Drawing.Color
            "Helvetica",              // font name as string
            EncodingType.Winansi,
            false,
            12f);                      // font size as float

        // Add the formatted text to page 4 at coordinates (200,200).
        // Page numbers are 1‑based.
        mend.AddText(formatted, 4, 200f, 200f);

        // Save the modified PDF.
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
