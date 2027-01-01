// Add Red Arial Header to PDF with PdfFileStamp
//
// Shows how to bind a PDF, create a red Arial header using FormattedText, add it with a 20‑point
// top margin, and save the modified document with PdfFileStamp.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.Drawing;
using System.IO;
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

        // PdfFileStamp implements IDisposable – use a using block for deterministic cleanup
        using (var stamp = new PdfFileStamp())
        {
            // Bind the source PDF
            stamp.BindPdf(inputPath);

            // Build the header text. Constructor order is:
            // (string text, System.Drawing.Color colour, string fontNameOrStyle,
            //  EncodingType encoding, bool embed, float fontSize)
            var header = new FormattedText(
                "Document Header",
                Color.Red,
                "Arial",
                EncodingType.Winansi,
                false,
                12f);

            // Add the header with a top margin of 20 points. PdfFileStamp does NOT have SetHeaderMargin;
            // the margin is supplied to AddHeader.
            stamp.AddHeader(header, 20f);

            // Save the modified PDF
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Header added and saved to '{outputPath}'.");
    }
}
