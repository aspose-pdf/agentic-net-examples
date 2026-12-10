// Resize Odd Pages with 6% Margins in PDF
//
// Shows how to load a PDF, iterate over odd‑numbered pages, apply a 6 % margin by adjusting page
// dimensions and margin settings, and save the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_resized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with Document – PdfFileEditor does not provide ResizePage in recent versions.
        Document doc = new Document(inputPath);

        // Iterate over pages and apply 6 % margins to odd‑numbered pages.
        for (int i = 1; i <= doc.Pages.Count; i++)
        {
            if (i % 2 == 0) // skip even pages
                continue;

            Page page = doc.Pages[i];
            double width  = page.PageInfo.Width;
            double height = page.PageInfo.Height;

            // 6 % margins on each side
            double marginX = width  * 0.06;
            double marginY = height * 0.06;

            // Reduce the page size by the margin amount and set explicit margins.
            // This effectively creates a white border around the existing content.
            page.PageInfo.Width  = width  - 2 * marginX;
            page.PageInfo.Height = height - 2 * marginY;
            page.PageInfo.Margin = new MarginInfo
            {
                Left   = marginX,
                Right  = marginX,
                Top    = marginY,
                Bottom = marginY
            };
        }

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
