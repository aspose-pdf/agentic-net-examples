// Apply Quarter-Height Stamp to Page 20 of a PDF
//
// Demonstrates using Aspose.Pdf.Facades.Stamp with PdfFileStamp to place a stamp sized to
// one‑quarter of the page height on a specific page (page 20) and save the modified PDF.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const int pageNumber = 20; // target page (1‑based index)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Get the height of the target page using the Document API.
            // ------------------------------------------------------------
            Document doc = new Document(inputPath);
            Page targetPage = doc.Pages[pageNumber];
            float quarterHeight = (float)(targetPage.PageInfo.Height / 4.0);

            // ------------------------------------------------------------
            // 2. Configure a Facades.Stamp – this object carries all
            //    positioning, sizing and page‑selection information.
            // ------------------------------------------------------------
            var stamp = new Aspose.Pdf.Facades.Stamp();
            // Use the same PDF page as the stamp source (any other image/logo
            // could be bound here with BindImage/BindLogo/BindTextState).
            stamp.BindPdf(inputPath, pageNumber);
            // Set the stamp size – both width and height are set to a quarter
            // of the original page height as requested.
            stamp.SetImageSize(quarterHeight, quarterHeight);
            // Apply the stamp only to the desired page.
            stamp.Pages = new[] { pageNumber };
            // Place the stamp in front of existing content (false = foreground).
            stamp.IsBackground = false;

            // ------------------------------------------------------------
            // 3. Apply the stamp to the document via PdfFileStamp.
            // ------------------------------------------------------------
            using (var pdfFileStamp = new PdfFileStamp())
            {
                pdfFileStamp.BindPdf(inputPath);
                pdfFileStamp.AddStamp(stamp); // single‑argument overload
                pdfFileStamp.Save(outputPath);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
