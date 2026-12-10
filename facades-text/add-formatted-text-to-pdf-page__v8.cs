// Add Formatted Text to Specific PDF Page Using PdfFileMend
//
// Shows how to bind a PDF, create a FormattedText with line breaks, place it on page 37 inside a
// defined rectangle, and save the modified document.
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

        // PdfFileMend does not implement IDisposable, instantiate directly.
        var mend = new PdfFileMend();
        mend.BindPdf(inputPath);

        // Rectangle coordinates (float values as required by the overload).
        float lowerLeftX = 100f;
        float lowerLeftY = 300f;
        float upperRightX = 400f;
        float upperRightY = 500f;

        // Text with line breaks.
        string rawText = "First line\nSecond line\nThird line";

        // Build a FormattedText object (Facades version) – Helvetica, black, 12 pt.
        var formatted = new FormattedText(
            rawText,
            System.Drawing.Color.Black,
            "Helvetica",
            EncodingType.Winansi,
            false,
            12f);

        // Target page 37 – AddText expects an int[] of page numbers.
        int[] pages = { 37 };

        // Add the formatted text to the specified rectangle on page 37.
        mend.AddText(formatted, pages, lowerLeftX, lowerLeftY, upperRightX, upperRightY);

        // Save the modified PDF.
        mend.Save(outputPath);
        mend.Close();
    }
}
