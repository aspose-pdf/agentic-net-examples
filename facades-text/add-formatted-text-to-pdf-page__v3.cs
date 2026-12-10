// Add Formatted Text with Line Breaks to a PDF Page using PdfFileMend
//
// Demonstrates how to bind an existing PDF, create a FormattedText object containing line breaks,
// place it on page 8 at specific coordinates, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf.Facades; // FormattedText, EncodingType, PdfFileMend

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileMend does NOT implement IDisposable, so instantiate without a using block.
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF document to the PdfFileMend instance.
        mend.BindPdf(inputPath);

        // Formatted text containing line breaks.
        string rawText = "First line\nSecond line\nThird line";

        // Build a FormattedText object required by PdfFileMend.AddText.
        // Use System.Drawing.Color for the colour argument, a font name (e.g., "Helvetica"),
        // EncodingType.Winansi, non‑bold, and a font size (float).
        FormattedText formatted = new FormattedText(
            rawText,
            Color.Black,
            "Helvetica",
            EncodingType.Winansi,
            false,
            12f);

        // Define the rectangle where the text will be placed (lower‑left and upper‑right corners).
        // PdfFileMend.AddText expects float values.
        float llx = 100f; // lower‑left X
        float lly = 150f; // lower‑left Y
        float urx = 500f; // upper‑right X (llx + width)
        float ury = 350f; // upper‑right Y (lly + height)

        // Add the formatted text to page 8. The method handles line‑break characters.
        mend.AddText(formatted, 8, llx, lly, urx, ury);

        // Save the modified PDF to the output file.
        mend.Save(outputPath);
        // Optional: close the PdfFileMend instance to release resources.
        mend.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
