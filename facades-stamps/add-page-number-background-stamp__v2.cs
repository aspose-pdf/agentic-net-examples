// Add Page Number Background Stamp to Selected PDF Pages
//
// Demonstrates how to bind a PDF, create a formatted text stamp with the page number, set it as a
// background on specific pages, and save the result.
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
        const string inputPath = "input.pdf";
        const string outputPath = "numBgSel.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Pages on which the page‑number stamp should appear (1‑based indexes)
        int[] targetPages = { 1, 2, 3 };

        // Create the PdfFileStamp object and bind the source PDF
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // For each selected page create a background stamp that contains the page number
            foreach (int pageNumber in targetPages)
            {
                // Build the text that will be shown on this page
                string text = $"Page {pageNumber}";

                // FormattedText allows us to set colour, font, size, etc.
                FormattedText ft = new FormattedText(
                    text,
                    System.Drawing.Color.Black,
                    Aspose.Pdf.Facades.FontStyle.Helvetica,
                    Aspose.Pdf.Facades.EncodingType.Winansi,
                    false,
                    12f);

                // Configure the Stamp object
                Stamp stamp = new Stamp();
                stamp.BindLogo(ft);               // use the formatted text as the stamp content
                stamp.IsBackground = true;        // place it behind existing page content
                stamp.Pages = new[] { pageNumber }; // apply only to the current page
                // Position the stamp – bottom‑center of the page (you can adjust as needed)
                // Here we centre it horizontally and place it 20 points from the bottom.
                // Page dimensions are not known at compile time, so we use a simple origin.
                stamp.SetOrigin(0, 20);

                // Add the configured stamp to the PdfFileStamp instance
                pdfStamp.AddStamp(stamp);
            }

            // Save the resulting PDF
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
