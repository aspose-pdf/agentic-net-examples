// Add Teal Courier New Footer to PDF
//
// Demonstrates loading a PDF with PdfFileStamp, creating a teal Courier New footer via
// FormattedText, applying it to all pages with a 9‑point bottom margin, and saving the result.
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

        // Load the PDF with the facade API
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // Create formatted text for the footer using the immutable FormattedText constructor
            var footer = new FormattedText(
                "This is a teal Courier New footer.",                // text (first line)
                System.Drawing.Color.FromArgb(0, 128, 128),          // teal colour (System.Drawing.Color)
                Aspose.Pdf.Facades.FontStyle.Courier,               // facade FontStyle enum – Courier
                EncodingType.Winansi,                               // encoding
                false,                                               // embed font?
                12);                                                 // font size

            // Add the footer to every page with a bottom margin of 9 points
            pdfStamp.AddFooter(footer, 9f);

            // Save the modified PDF
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
