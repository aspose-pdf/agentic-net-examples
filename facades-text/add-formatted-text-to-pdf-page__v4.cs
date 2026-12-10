// Add Formatted Text to Specific PDF Page Using PdfFileMend
//
// Shows how to bind an existing PDF, insert formatted text inside a rectangle on page 9 without
// word wrap, and save the modified document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string text       = "Sample formatted text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the source PDF
        PdfFileMend mend = new PdfFileMend();
        mend.BindPdf(inputPath);

        // Rectangle coordinates (lower‑left X/Y, upper‑right X/Y)
        float lowerLeftX  = 50f;
        float lowerLeftY  = 50f;
        float upperRightX = 350f;
        float upperRightY = 350f;

        // Build formatted text (no word‑wrap is the default behaviour of AddText)
        FormattedText formatted = new FormattedText(
            text,
            Color.Black,               // System.Drawing.Color
            "Helvetica",              // font name or FontStyle enum value
            EncodingType.Winansi,
            false,                     // isBold
            12f);                      // font size

        // Add the text to page 9 (single‑page array)
        int[] pages = { 9 };
        mend.AddText(formatted, pages, lowerLeftX, lowerLeftY, upperRightX, upperRightY);

        // Save the modified PDF
        mend.Save(outputPath);
        mend.Close();
    }
}
