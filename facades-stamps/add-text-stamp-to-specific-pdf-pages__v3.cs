// Add Text Stamp to Specific PDF Pages
//
// Shows how to load a PDF, create a formatted text stamp, apply it to pages 1 and 10 at a given
// origin, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "contract.pdf";
        const string outputPath = "contract_pages.pdf";
        const string stampText = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create formatted text that will be used for the stamp
        var formatted = new FormattedText(
            stampText,
            Color.Black,               // text colour
            "Helvetica",              // font name
            EncodingType.Winansi,
            false,                     // isBold
            12f);                      // font size

        // Configure a Facade Stamp
        var stamp = new Stamp();
        stamp.BindLogo(formatted);   // bind the text to the stamp
        stamp.SetOrigin(5f, 5f);     // position of the stamp (X, Y)
        stamp.Pages = new[] { 1, 10 }; // apply only to pages 1 and 10 (1‑based)
        stamp.IsBackground = true;   // optional – place behind existing content

        // Apply the stamp using PdfFileStamp
        using var pdfStamp = new PdfFileStamp();
        pdfStamp.BindPdf(inputPath);
        pdfStamp.AddStamp(stamp);
        pdfStamp.Save(outputPath);
        pdfStamp.Close();

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
