// Adjust PDF Margins and Add Numbered Heading
//
// Demonstrates how to set custom left, right, top, and bottom margins for all pages of a PDF, then
// add a bold numbered heading on the first page using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Adjust margins for every page (units are points; 1 inch = 72 points)
            foreach (Page page in doc.Pages)
            {
                page.PageInfo.Margin = new MarginInfo
                {
                    Left = 50,   // left margin
                    Right = 50,  // right margin
                    Top = 70,    // top margin
                    Bottom = 70  // bottom margin
                };
            }

            // Add a heading with numbering on the first page
            Page firstPage = doc.Pages[1]; // 1‑based indexing

            // Create a TextFragment that represents the heading. Since the core API
            // does not expose a dedicated List/ListItem type, we simulate numbering
            // by prefixing the text with the desired number.
            TextFragment heading = new TextFragment("1. Introduction");
            heading.TextState.FontSize = 18;                 // larger font for heading
            heading.TextState.FontStyle = FontStyles.Bold;   // bold heading
            heading.TextState.Font = FontRepository.FindFont("Helvetica");
            // Position the heading at the top of the page (optional – you can adjust as needed)
            heading.Position = new Position(0, 0);

            // Add the heading to the page's paragraph collection
            firstPage.Paragraphs.Add(heading);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
