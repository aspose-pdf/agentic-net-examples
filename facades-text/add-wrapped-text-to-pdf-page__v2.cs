// Add Wrapped Text to Specific PDF Page Using PdfFileMend
//
// Shows how to bind a PDF, enable word‑wrap, and insert formatted text that automatically wraps
// within a defined rectangle on page 28, then save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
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

        // PdfFileMend does NOT implement IDisposable, so we manage its lifetime manually.
        var mend = new PdfFileMend();
        mend.BindPdf(inputPath);

        // Enable word‑wrap for text added via PdfFileMend.
        mend.IsWordWrap = true;
        mend.WrapMode = WordWrapMode.ByWords;

        // Define the rectangle (lower‑left x/y, upper‑right x/y) where the text will be placed.
        var rect = new Aspose.Pdf.Rectangle(50, 500, 350, 700);

        // Create the formatted text.  The constructor takes colour (System.Drawing.Color),
        // font name, encoding, embed‑font flag and font size.
        var formatted = new FormattedText(
            "This is a sample wrapped text added to page 28 using FormattedText. It will automatically wrap within the defined rectangle.",
            System.Drawing.Color.Black,
            "Arial",
            EncodingType.Winansi,
            false,
            12);

        // Add the wrapped text to page 28 inside the rectangle.
        // AddText expects float values for the coordinates, so we cast the double
        // properties of Rectangle to float.
        mend.AddText(formatted, 28,
            (float)rect.LLX,
            (float)rect.LLY,
            (float)rect.URX,
            (float)rect.URY);

        // Save the modified PDF and release resources.
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
