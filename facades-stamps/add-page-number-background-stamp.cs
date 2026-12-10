// Add Page Number Background Stamp to All PDF Pages
//
// Demonstrates how to bind a PDF with PdfFileStamp, create a formatted page-number stamp, set it as
// a background, and apply it to every page.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // FormattedText, EncodingType
using System.Drawing; // System.Drawing.Color

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "numBgAll.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the target PDF to a PdfFileStamp facade
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // Determine total page count
            var doc = new Aspose.Pdf.Document(inputPath);
            int totalPages = doc.Pages.Count;
            int[] allPages = Enumerable.Range(1, totalPages).ToArray();

            // Create formatted text for the page number stamp
            var formatted = new FormattedText(
                "Page #",
                System.Drawing.Color.Black,
                Aspose.Pdf.Facades.FontStyle.Helvetica,
                EncodingType.Winansi,
                false,
                12f);

            // Configure the facade Stamp: bind the formatted text, set as background, apply to all pages
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindLogo(formatted);
            stamp.IsBackground = true; // place behind existing content
            stamp.Pages = allPages;    // apply to every page

            // Add the stamp to the PdfFileStamp and save
            pdfStamp.AddStamp(stamp);
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
