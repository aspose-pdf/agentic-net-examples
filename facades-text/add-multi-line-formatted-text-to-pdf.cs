// Add Multi-line Formatted Text to a PDF Page Using PdfFileMend
//
// Demonstrates binding an existing PDF, creating formatted text lines, placing them on page two
// within a rectangle, and saving the result using Aspose.Pdf.Facades.PdfFileMend.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileMend does not implement IDisposable; no using block needed
        var mend = new PdfFileMend();

        // Bind the existing PDF document
        mend.BindPdf(inputPath);

        // First line: Arial, 14pt, regular, blue
        var line1 = new Aspose.Pdf.Facades.FormattedText(
            "First line of formatted text",
            System.Drawing.Color.Blue,
            "Arial",
            Aspose.Pdf.Facades.EncodingType.Winansi,
            false,
            14);

        // Second line: Times New Roman, 12pt, regular, dark green
        var line2 = new Aspose.Pdf.Facades.FormattedText(
            "Second line with different style",
            System.Drawing.Color.DarkGreen,
            "Times New Roman",
            Aspose.Pdf.Facades.EncodingType.Winansi,
            false,
            12);

        // Add the first line to page 2 within rectangle (50,400)-(400,600)
        // AddText(text, pageNumber, llx, lly, urx, ury)
        // Position the first line near the top of the rectangle
        mend.AddText(line1, 2, 50f, 560f, 400f, 600f);

        // Add the second line just below the first line
        mend.AddText(line2, 2, 50f, 520f, 400f, 560f);

        // Save the modified PDF
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
