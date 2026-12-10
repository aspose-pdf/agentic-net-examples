// Add Text Stamp to Specific PDF Pages
//
// Demonstrates loading a PDF with PdfFileStamp, creating a formatted text stamp, applying it to
// pages 2, 4, and 6 in the foreground, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "guide.pdf";
        const string outputPath = "guide_fg.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the source PDF to PdfFileStamp
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPath);

                // Build the formatted text that will be used as a stamp
                var formatted = new FormattedText(
                    "Sample Text",
                    System.Drawing.Color.Black,                     // fully qualified to avoid ambiguity
                    Aspose.Pdf.Facades.FontStyle.Helvetica,        // fully qualified enum
                    EncodingType.Winansi,
                    false,
                    14);

                // Create a generic Stamp, bind the formatted text to it
                var stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindLogo(formatted);
                stamp.IsBackground = false;               // place in foreground
                stamp.Pages = new[] { 2, 4, 6 };           // target pages (1‑based)

                // Apply the stamp to the selected pages
                pdfStamp.AddStamp(stamp);

                // Save the modified PDF
                pdfStamp.Save(outputPath);
            }

            Console.WriteLine($"Text stamp added to pages 2,4,6 and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
