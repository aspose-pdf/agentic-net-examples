// Resize PDF Pages 14‑16 with 9% Margins
//
// Shows how to apply uniform 9% margins to specific pages (14‑16) of a PDF using Aspose.Pdf's
// Document, Page, and MarginInfo classes, then save the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "resized_output.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Load the PDF document (PdfFileEditor does not provide ResizePageContent)
        Document pdfDoc = new Document(inputPath);

        // Pages to be resized (14, 15, 16) – 1‑based indexing used by Aspose.Pdf
        int[] pagesToResize = new int[] { 14, 15, 16 };

        // 9% margins on all sides. Margins are expressed in points, so we calculate
        // 9 % of the page width/height for each page.
        const double marginFactor = 0.09;

        foreach (int pageNumber in pagesToResize)
        {
            // Guard against out‑of‑range page numbers (e.g., if the source PDF has fewer pages)
            if (pageNumber < 1 || pageNumber > pdfDoc.Pages.Count)
                continue;

            Page page = pdfDoc.Pages[pageNumber];
            double leftMargin   = page.Rect.Width  * marginFactor;
            double rightMargin  = leftMargin;
            double topMargin    = page.Rect.Height * marginFactor;
            double bottomMargin = topMargin;

            // Apply the margins via MarginInfo (part of Aspose.Pdf core API)
            page.PageInfo.Margin = new MarginInfo
            {
                Left   = leftMargin,
                Right  = rightMargin,
                Top    = topMargin,
                Bottom = bottomMargin
            };
        }

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Pages 14‑16 have been resized with 9% margins and saved to '{outputPath}'.");
    }
}
