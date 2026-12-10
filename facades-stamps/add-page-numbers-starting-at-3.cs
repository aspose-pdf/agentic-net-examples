// Add Page Numbers Starting at 3 to First Three Pages
//
// Shows how to bind a PDF with PdfFileStamp, set a custom starting number for page numbering, add
// page numbers to a specific range (pages 1‑3), and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "start3_123.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileStamp does NOT implement IDisposable, so we use a plain instance.
        PdfFileStamp stamp = new PdfFileStamp();
        stamp.BindPdf(inputPath);

        // Set the starting number for page numbering (pages 1‑3 will be 3,4,5).
        stamp.StartingNumber = 3;

        // Define how the page number should look.
        // "{0}" is a placeholder that Aspose.Pdf replaces with the actual page number.
        var formatted = new FormattedText(
            "{0}",
            System.Drawing.Color.Black,
            Aspose.Pdf.Facades.FontStyle.Helvetica,
            EncodingType.Winansi,
            false,
            12);

        // Add page numbers only to pages 1 through 3.
        stamp.AddPageNumber(formatted, 1, 3);

        // Save the stamped PDF.
        stamp.Save(outputPath);
        // Optional: close the stamp (not required, but safe).
        stamp.Close();

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
