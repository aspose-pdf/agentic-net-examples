// Resize PDF Pages with 10% Margins Using Aspose.Pdf
//
// Demonstrates loading a PDF, applying 10% margins to pages 3‑5, and saving the modified document
// using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "resized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdfDoc = new Document(inputPath);

        // Process pages 3 through 5 (inclusive)
        for (int pageNum = 3; pageNum <= 5 && pageNum <= pdfDoc.Pages.Count; pageNum++)
        {
            Page page = pdfDoc.Pages[pageNum];

            // Calculate 10% of width/height as margin values
            double leftMargin   = page.PageInfo.Width  * 0.10;
            double rightMargin  = leftMargin; // same as left
            double topMargin    = page.PageInfo.Height * 0.10;
            double bottomMargin = topMargin;   // same as top

            // Apply the margins to the page. Setting MarginInfo changes the page's media box
            // and effectively adds the requested empty space around the existing content.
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
        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
