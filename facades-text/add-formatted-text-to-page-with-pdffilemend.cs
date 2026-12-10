// Add Formatted Text to Specific Page Using PdfFileMend
//
// Shows how to bind a PDF, create formatted text, and place it inside a defined rectangle on page
// 10 without using WrapMode, then save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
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

        // Create PdfFileMend instance (does NOT implement IDisposable)
        PdfFileMend mend = new PdfFileMend();

        // Bind the source PDF
        mend.BindPdf(inputPath);

        // Create formatted text using Facades.FormattedText and System.Drawing.Color
        FormattedText fText = new FormattedText(
            "Sample formatted text",   // text
            Color.Black,                // color (System.Drawing.Color)
            "Helvetica",               // font name
            EncodingType.Winansi,       // encoding
            false,                      // isItalic
            12f);                       // font size

        // Define the page(s) to which the text will be added (page 10)
        int[] pages = { 10 };

        // Add the formatted text to the specified rectangle on page 10
        // Rectangle defined by lower‑left (100,200) and upper‑right (400,500)
        mend.AddText(fText, pages, 100f, 200f, 400f, 500f);

        // Save the modified PDF
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
