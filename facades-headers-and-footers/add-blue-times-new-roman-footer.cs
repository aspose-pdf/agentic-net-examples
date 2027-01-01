// Add Blue Times New Roman Footer to PDF using PdfFileStamp
//
// Demonstrates binding a PDF with PdfFileStamp, creating a blue Times New Roman footer via
// FormattedText with a 30‑point bottom margin, and saving the stamped document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing; // for Color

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

        // Bind the PDF to the stamp processor and add a blue Times New Roman footer
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // FormattedText constructor: (text, System.Drawing.Color, fontNameOrStyle, EncodingType, bool embedded, float size)
            var footer = new FormattedText(
                "Confidential – Footer Text",
                Color.Blue,
                "Times New Roman",
                EncodingType.Winansi,
                false,          // embedded flag
                12);            // font size

            // Add the footer with a bottom margin of 30 points
            pdfStamp.AddFooter(footer, 30f);

            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
