// Add Wrapped Text to Specific PDF Page Using PdfFileMend
//
// Demonstrates binding an existing PDF, setting word‑wrap mode to ByWords, and adding text inside a
// rectangle on page 31 before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string textToAdd = "Accessible text added with word wrap.";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileMend does NOT implement IDisposable, so no using block is needed
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF document
        mend.BindPdf(inputPath);

        // Set word wrap mode to wrap by words
        mend.WrapMode = WordWrapMode.ByWords;

        // Build a FormattedText instance (required by AddText)
        // Fully qualify FontStyle to avoid ambiguity with System.Drawing.FontStyle
        FormattedText formatted = new FormattedText(
            textToAdd,
            System.Drawing.Color.Black,
            Aspose.Pdf.Facades.FontStyle.Helvetica,
            EncodingType.Winansi,
            false,
            12f); // font size

        // Define the rectangle coordinates (lower‑left X/Y and upper‑right X/Y)
        float lowerLeftX = 100f;
        float lowerLeftY = 100f;
        float upperRightX = 500f;
        float upperRightY = 500f;

        // Add the text to page 31 within the defined rectangle
        int[] pages = new int[] { 31 };
        mend.AddText(formatted, pages, lowerLeftX, lowerLeftY, upperRightX, upperRightY);

        // Save the modified PDF to the output path
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Text added and PDF saved to '{outputPath}'.");
    }
}
