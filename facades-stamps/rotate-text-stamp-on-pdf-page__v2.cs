// Rotate Text Stamp on Specific PDF Page
//
// Shows how to load a PDF with PdfFileStamp, create a formatted text stamp, rotate it 330 degrees
// on page 28, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileStamp, Stamp, FormattedText, FontStyle, EncodingType

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";   // source PDF
        const string outputPath = "output.pdf"; // result PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF that will receive the stamp
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // Build the text that will be stamped – use FormattedText because PdfFileStamp works with Facades.Stamp
            var formatted = new FormattedText(
                "Rotated Stamp",
                System.Drawing.Color.Blue,                     // fully‑qualified colour
                Aspose.Pdf.Facades.FontStyle.Helvetica,        // fully‑qualified enum to avoid ambiguity
                EncodingType.Winansi,
                false,
                24);                                            // font size

            // Create a Facades.Stamp and bind the FormattedText to it
            var stamp = new Stamp();
            stamp.BindLogo(formatted);               // attaches the text to the stamp
            stamp.Pages = new[] { 28 };              // target page (1‑based)
            stamp.Rotation = 330f;                   // rotate 330 degrees (SetRotation does not exist)
            stamp.Opacity = 1.0f;                    // fully opaque (optional)

            // Apply the stamp to the document
            pdfStamp.AddStamp(stamp);

            // Save the modified PDF
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPath}'.");
    }
}
