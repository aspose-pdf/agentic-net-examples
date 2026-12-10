// Set Page Margins and Add Numbered Heading to PDF
//
// Demonstrates how to set top and bottom margins on a PDF page, create a heading with Arabic
// numbering, insert it at the start of the page, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Heading, NumberingStyle, MarginInfo

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set top and bottom margins on the first page (1‑based indexing)
            // Margin values are in points (1 inch = 72 points)
            doc.Pages[1].PageInfo.Margin = new MarginInfo
            {
                Top = 72,    // 1 inch top margin
                Bottom = 72 // 1 inch bottom margin
                // Left and Right margins remain unchanged
            };

            // Create a heading and apply an Arabic numbering style
            Heading heading = new Heading(1) // level 1 heading
            {
                Text = "Heading Title",
                Style = NumberingStyle.NumeralsArabic // decimal numbering
            };

            // Insert the heading at the beginning of the page's content
            // Paragraphs collection is 1‑based; Insert at index 1 to place it first
            doc.Pages[1].Paragraphs.Insert(1, heading);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated margins and heading: {outputPath}");
    }
}
