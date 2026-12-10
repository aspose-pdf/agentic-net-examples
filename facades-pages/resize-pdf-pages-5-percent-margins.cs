// Resize PDF Pages with 5% Margins
//
// Shows how to open a PDF, apply a 5% margin to the first two pages, and save the updated document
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
            // Apply a 5% margin to page 1 (if it exists)
            if (doc.Pages.Count >= 1)
            {
                Page page1 = doc.Pages[1];
                double marginW = page1.PageInfo.Width  * 0.05;
                double marginH = page1.PageInfo.Height * 0.05;
                page1.PageInfo.Margin = new MarginInfo
                {
                    Left   = marginW,
                    Right  = marginW,
                    Top    = marginH,
                    Bottom = marginH
                };
            }

            // Apply a 5% margin to page 2 (if it exists)
            if (doc.Pages.Count >= 2)
            {
                Page page2 = doc.Pages[2];
                double marginW = page2.PageInfo.Width  * 0.05;
                double marginH = page2.PageInfo.Height * 0.05;
                page2.PageInfo.Margin = new MarginInfo
                {
                    Left   = marginW,
                    Right  = marginW,
                    Top    = marginH,
                    Bottom = marginH
                };
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
