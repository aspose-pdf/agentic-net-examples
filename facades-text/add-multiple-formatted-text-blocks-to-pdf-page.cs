// Add Multiple Formatted Text Blocks to a Specific PDF Page
//
// Shows how to bind a PDF with PdfFileMend, create FormattedText objects, place three text blocks
// on page 32 at given coordinates, and save the modified document.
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

        // PdfFileMend does not implement IDisposable, so we instantiate it directly.
        var mend = new Aspose.Pdf.Facades.PdfFileMend();
        mend.BindPdf(inputPath);

        // Helper to create a FormattedText instance.
        FormattedText CreateFormattedText(string text)
        {
            // Constructor: FormattedText(string text, System.Drawing.Color color,
            //                         Aspose.Pdf.Facades.FontStyle fontStyle,
            //                         Aspose.Pdf.Facades.EncodingType encoding,
            //                         bool embed, float fontSize)
            return new FormattedText(
                text,
                System.Drawing.Color.Black,
                Aspose.Pdf.Facades.FontStyle.Helvetica,
                Aspose.Pdf.Facades.EncodingType.Winansi,
                false,
                12f);
        }

        // Add three formatted text blocks to page 32 at the specified coordinates.
        // PdfFileMend.AddText overload: AddText(FormattedText text, int pageNumber, float x, float y)
        mend.AddText(CreateFormattedText("First block"), 32, 100f, 100f);
        mend.AddText(CreateFormattedText("Second block"), 32, 200f, 200f);
        mend.AddText(CreateFormattedText("Third block"), 32, 300f, 300f);

        // Save the modified PDF.
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
