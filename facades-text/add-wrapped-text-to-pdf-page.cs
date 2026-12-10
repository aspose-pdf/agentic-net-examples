// Add Wrapped Text to Specific PDF Page Using PdfFileMend
//
// Demonstrates binding a PDF, setting word‑wrap mode, and adding text inside a rectangle on page
// 10, then saving the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string text = "Sample accessible text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a FormattedText instance required by PdfFileMend.AddText
        var formatted = new FormattedText(
            text,
            System.Drawing.Color.Black,          // colour must be System.Drawing.Color
            "Helvetica",                        // font name (or FontStyle enum)
            EncodingType.Winansi,
            false,
            12f);                                 // font size as float

        // Pages are 1‑based; we need only page 10
        int[] pages = { 10 };

        // Rectangle coordinates as float values
        float lowerLeftX = 100f;
        float lowerLeftY = 100f;
        float upperRightX = 400f;
        float upperRightY = 400f;

        // Initialise PdfFileMend and apply the changes
        PdfFileMend mend = new PdfFileMend();
        mend.BindPdf(inputPath);
        mend.WrapMode = WordWrapMode.ByWords;
        mend.AddText(formatted, pages, lowerLeftX, lowerLeftY, upperRightX, upperRightY);
        mend.Save(outputPath);
        mend.Close(); // optional but good practice

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
