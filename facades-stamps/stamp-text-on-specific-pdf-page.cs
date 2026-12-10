// Stamp Text on Specific PDF Page at Custom Position
//
// Demonstrates loading a PDF, calculating the X coordinate from the page width, creating a text
// stamp, positioning it at (pageWidth-50, 50) on page 30, and saving the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Drawing; // keep for other drawing types if needed

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stamped_output.pdf";
        const int targetPage = 30;
        const double marginRight = 50; // distance from right edge
        const double marginBottom = 50; // distance from bottom edge

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        double stampX;

        // Obtain the width of the target page
        using (Document doc = new Document(inputPath))
        {
            if (targetPage < 1 || targetPage > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPage} out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPage];
            stampX = page.PageInfo.Width - marginRight;
        }

        // Build the text that will be used as a stamp
        var formatted = new FormattedText(
            "Sample Stamp",
            System.Drawing.Color.Black,
            Aspose.Pdf.Facades.FontStyle.Helvetica,
            EncodingType.Winansi,
            false,
            12);

        // Create a Facades stamp and bind the formatted text
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindLogo(formatted);               // use the text as a logo
        stamp.Pages = new[] { targetPage };      // apply only to page 30
        stamp.SetOrigin((float)stampX, (float)marginBottom);   // position (pageWidth-50, 50)
        stamp.IsBackground = false;              // place on top of existing content

        // Apply the stamp to the document
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(stamp);
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
