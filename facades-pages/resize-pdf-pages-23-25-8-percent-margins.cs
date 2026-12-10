// Resize PDF Pages 23-25 with 8% Margins
//
// Demonstrates loading a PDF with Aspose.Pdf, applying 8% margins to pages 23‑25, and saving the
// modified document.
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
        const string outputPath = "output_resized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document.
        Document doc = new Document(inputPath);

        // Verify that pages 23‑25 exist.
        if (doc.Pages.Count < 25)
        {
            Console.Error.WriteLine("The document does not contain pages 23‑25.");
            return;
        }

        // Process pages 23, 24, 25.
        for (int pageNumber = 23; pageNumber <= 25; pageNumber++)
        {
            Page page = doc.Pages[pageNumber];
            double pageWidth  = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;

            // 8 % margins on each side.
            double marginX = pageWidth  * 0.08;
            double marginY = pageHeight * 0.08;

            // Apply margins to the page.
            page.PageInfo.Margin = new MarginInfo
            {
                Left   = marginX,
                Right  = marginX,
                Top    = marginY,
                Bottom = marginY
            };
        }

        // Save the edited PDF.
        doc.Save(outputPath);
        Console.WriteLine($"Pages 23‑25 resized with 8% margins and saved to '{outputPath}'.");
    }
}
