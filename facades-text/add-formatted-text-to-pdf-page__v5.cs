// Add Formatted Text to Specific PDF Page
//
// Shows how to bind an existing PDF with PdfFileMend, create a FormattedText object, place it on
// page nine, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string textToAdd = "Sample text added to page nine.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the existing PDF file to the PdfFileMend facade.
            var pdfMend = new PdfFileMend();
            pdfMend.BindPdf(inputPath);

            // Build a FormattedText object. Fully‑qualify the colour and the font style to avoid
            // the System.Drawing / Aspose.Pdf.Facades naming clash.
            var formatted = new FormattedText(
                textToAdd,                                 // text
                System.Drawing.Color.Black,                // text colour (System.Drawing.Color)
                Aspose.Pdf.Facades.FontStyle.Helvetica,   // font style (Aspose.Pdf.Facades.FontStyle)
                Aspose.Pdf.Facades.EncodingType.Winansi,  // encoding
                false,                                     // embed font?
                12f);                                      // font size

            // Add the formatted text to page 9 at coordinates (100, 100).
            pdfMend.AddText(formatted, 9, 100f, 100f);

            // Save the modified PDF.
            pdfMend.Save(outputPath);
            pdfMend.Close();

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
