// Add Dark Red Tahoma Footer to PDF with PdfFileStamp
//
// Demonstrates loading a PDF, creating a dark‑red Tahoma footer using FormattedText, and stamping
// it on every page with PdfFileStamp.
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

        // Load the PDF and apply a footer using PdfFileStamp
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            // Bind the source PDF
            fileStamp.BindPdf(inputPath);

            // Create formatted text for the footer (constructor sets text, colour, font name, encoding, embed flag, size)
            FormattedText footer = new FormattedText(
                "Confidential",                // text
                Color.DarkRed,                  // text colour (System.Drawing.Color)
                "Tahoma",                      // font name (string, not Font object)
                EncodingType.Winansi,           // encoding
                false,                          // embed font?
                12);                            // font size (points)

            // Create a Stamp, bind the FormattedText as a logo, and position it at the bottom margin (14 points from the page bottom)
            Stamp stamp = new Stamp();
            stamp.BindLogo(footer);
            // Origin is the lower‑left corner of the text. Placing it at (0,14) gives a 14‑point bottom margin.
            stamp.SetOrigin(0, 14);
            // Ensure the stamp is drawn on top of the page content (default is foreground).
            stamp.IsBackground = false;

            // Add the stamp (footer) to all pages
            fileStamp.AddStamp(stamp);

            // Save the modified PDF
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
