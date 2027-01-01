// Add Magenta Draft Footer to PDF using PdfFileStamp
//
// Demonstrates how to bind a PDF, create a formatted magenta "Draft" footer with a 5‑point bottom
// margin using PdfFileStamp, and save the stamped document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileStamp implements IDisposable – wrap in using for deterministic cleanup.
        using (var pdfStamp = new PdfFileStamp())
        {
            // Bind the source PDF.
            pdfStamp.BindPdf(inputPath);

            // Create formatted text for the footer via the constructor (FormattedText is immutable).
            var formattedFooter = new FormattedText(
                "Draft",                     // text
                System.Drawing.Color.Magenta, // colour (System.Drawing.Color)
                "Arial",                     // font name
                EncodingType.Winansi,         // encoding
                false,                        // embed flag
                12);                          // font size

            // Create a Stamp, bind the formatted text, and position it.
            var stamp = new Stamp();
            stamp.BindLogo(formattedFooter);
            // Origin (0,5) places the text 5 points above the bottom edge of each page.
            stamp.SetOrigin(0, 5);
            // Make the stamp act as a background element (footer).
            stamp.IsBackground = true;

            // Add the stamp to all pages.
            pdfStamp.AddStamp(stamp);

            // Save the stamped PDF.
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
