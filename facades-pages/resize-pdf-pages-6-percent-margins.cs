// Resize PDF Pages with 6% Margins
//
// Shows how to open a PDF, apply a 6% margin to pages 20‑22, and save the updated document using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_resized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document. Document implements IDisposable, so we use a using block.
        using (Document doc = new Document(inputPath))
        {
            // Apply a 6% margin to pages 20‑22.
            for (int pageNum = 20; pageNum <= 22; pageNum++)
            {
                // Skip if the document has fewer pages.
                if (pageNum > doc.Pages.Count)
                {
                    Console.WriteLine($"Page {pageNum} does not exist, skipping.");
                    continue;
                }

                Page page = doc.Pages[pageNum];
                double width = page.PageInfo.Width;
                double height = page.PageInfo.Height;

                // 6% of width/height as margins on each side.
                double marginX = width * 0.06;
                double marginY = height * 0.06;

                // Set the margins for the page. MarginInfo lives in Aspose.Pdf.
                page.PageInfo.Margin = new MarginInfo
                {
                    Left = marginX,
                    Right = marginX,
                    Top = marginY,
                    Bottom = marginY
                };
            }

            // Save the updated document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized pages saved to '{outputPath}'.");
    }
}
