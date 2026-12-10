// Resize PDF Pages with 8% Margins
//
// Shows how to open a PDF, apply an 8 % margin to the first three pages, and save the edited
// document using Aspose.Pdf.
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
        const string outputPath = "resized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document (Document implements IDisposable)
        using (Document doc = new Document(inputPath))
        {
            int pageCount = doc.Pages.Count;

            // Apply 8% margins to pages 1‑3 (or fewer if the document is shorter)
            for (int i = 1; i <= 3 && i <= pageCount; i++)
            {
                Page page = doc.Pages[i];
                double width  = page.Rect.URX - page.Rect.LLX;
                double height = page.Rect.URY - page.Rect.LLY;

                // 8 % margins on each side
                double marginW = width  * 0.08;
                double marginH = height * 0.08;

                // Set the margins via PageInfo.Margin (MarginInfo)
                page.PageInfo.Margin = new MarginInfo
                {
                    Left   = marginW,
                    Right  = marginW,
                    Top    = marginH,
                    Bottom = marginH
                };
            }

            // Save the edited PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Pages 1‑3 resized with 8% margins and saved to '{outputPath}'.");
    }
}
