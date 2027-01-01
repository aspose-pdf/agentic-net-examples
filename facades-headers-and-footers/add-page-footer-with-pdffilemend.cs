// Add Blue Page Footer to PDF Using PdfFileStamp
//
// Demonstrates loading a PDF with PdfFileStamp, creating a blue "Page X of Y" footer using
// FormattedText, applying it to all pages with a bottom margin, and saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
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

        // Load the PDF and apply a footer stamp
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            // Bind the source PDF file
            stamp.BindPdf(inputPath);

            // Create formatted text for the footer. Fully qualify ambiguous types.
            var footer = new FormattedText(
                "Page {0} of {1}",                // text with placeholders
                System.Drawing.Color.Blue,        // colour – fully qualified
                Aspose.Pdf.Facades.FontStyle.Helvetica, // font style – fully qualified
                EncodingType.Winansi,             // encoding
                false,                            // embed the font?
                12);                              // font size

            // Add the footer to every page with a bottom margin of 15 points.
            stamp.AddFooter(footer, 15f);

            // Save the stamped PDF
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}