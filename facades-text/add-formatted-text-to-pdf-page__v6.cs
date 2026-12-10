// Add Formatted Text to Specific PDF Page using PdfFileMend
//
// Demonstrates binding an existing PDF with PdfFileMend, creating a FormattedText object, and
// placing non‑wrapped text at coordinates (200,200) on page 29, then saving the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string textToAdd  = "Sample formatted text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create PdfFileMend instance (does NOT implement IDisposable)
            PdfFileMend mend = new PdfFileMend();

            // Bind the existing PDF document
            mend.BindPdf(inputPath);

            // Construct FormattedText via its constructor (no property setters)
            FormattedText formatted = new FormattedText(
                textToAdd,
                System.Drawing.Color.Black,                         // color (System.Drawing.Color)
                Aspose.Pdf.Facades.FontStyle.Helvetica,            // font style
                Aspose.Pdf.Facades.EncodingType.Winansi,           // encoding
                false,                                              // underline flag (example)
                12f);                                               // font size

            // Add the formatted text at coordinates (200,200) on page 29
            // Page numbers are 1‑based; ensure the document has at least 29 pages.
            mend.AddText(formatted, 29, 200, 200);

            // Save the modified PDF
            mend.Save(outputPath);

            Console.WriteLine($"PDF saved with formatted text at page 29: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}