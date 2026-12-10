// Add Text Stamp with Background to PDF
//
// Loads a PDF, creates a text stamp at a specific origin with a background flag, and saves the
// stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // System.Drawing.Color, etc.
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "guide.pdf";
        const string outputPath = "guide_bg_origin.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create a FormattedText object (Aspose.Pdf.Facades) for the stamp
            var formatted = new FormattedText(
                "Sample Text",
                System.Drawing.Color.Black,                     // fully‑qualified System.Drawing.Color
                Aspose.Pdf.Facades.FontStyle.Helvetica,          // fully‑qualified FontStyle
                EncodingType.Winansi,
                false,
                12f);

            // Configure the stamp: bind the FormattedText, set origin and background flag
            var stamp = new Stamp();
            stamp.BindLogo(formatted);          // BindLogo accepts FormattedText
            stamp.SetOrigin(10, 10);            // position (X, Y) in points
            stamp.IsBackground = true;         // place behind existing content

            // Apply the stamp to the PDF
            using (var pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPath);
                pdfStamp.AddStamp(stamp);
                pdfStamp.Save(outputPath);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
