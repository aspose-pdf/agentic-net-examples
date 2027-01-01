// Add Orange Arial Footer to PDF
//
// Demonstrates loading a PDF with PdfFileStamp, creating an orange Arial footer using
// FormattedText, positioning it 8 points from the bottom, and saving the updated document.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF.
        var fileStamp = new PdfFileStamp();
        fileStamp.BindPdf(inputPath);

        // Create the formatted text for the footer.
        // Constructor: (text, textColor, fontName, encoding, embed, size)
        var footerText = new FormattedText(
            "This is an orange Arial footer.",
            Color.Orange,
            "Arial",
            EncodingType.Winansi,
            false,
            12);

        // Create a Stamp, bind the formatted text, and position it.
        var stamp = new Stamp();
        stamp.BindLogo(footerText);
        // Origin is measured from the lower‑left corner. Bottom margin = 8 points.
        stamp.SetOrigin(0, 8);
        // By default the stamp is applied to all pages; no need to set stamp.Pages.

        // Apply the stamp and save.
        fileStamp.AddStamp(stamp);
        fileStamp.Save(outputPath);
        fileStamp.Close();

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
