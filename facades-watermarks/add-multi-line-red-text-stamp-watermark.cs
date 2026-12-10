// Add Multi-Line Red Text Stamp Watermark to PDF
//
// Demonstrates loading a PDF with PdfFileStamp, creating a multi-line formatted text stamp in red,
// applying it as a diagonal background watermark to all pages, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF.
        var fileStamp = new PdfFileStamp();
        fileStamp.BindPdf(inputPath);

        // Build the multi‑line formatted text. First line in constructor, additional lines via AddNewLineText.
        var formatted = new FormattedText(
            "Confidential",
            System.Drawing.Color.Red,                     // fully‑qualified colour
            Aspose.Pdf.Facades.FontStyle.HelveticaBold,   // fully‑qualified FontStyle enum from the Facade
            EncodingType.Winansi,
            false,                                        // embed font?
            48);                                          // font size
        formatted.AddNewLineText("Do Not Distribute");

        // Create a Stamp, bind the formatted text as a logo (watermark), and set visual options.
        var stamp = new Stamp();
        stamp.BindLogo(formatted);
        stamp.SetOrigin(0, 0);               // origin (center alignment not supported on Stamp facade)
        stamp.Rotation = 45;                 // diagonal watermark
        stamp.Opacity = 0.3f;                // semi‑transparent
        stamp.IsBackground = true;          // render behind page content

        // Apply the stamp to every page.
        fileStamp.AddStamp(stamp);

        // Save the result and release resources.
        fileStamp.Save(outputPath);
        fileStamp.Close();

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
