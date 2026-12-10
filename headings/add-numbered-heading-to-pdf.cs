// Add Numbered Heading to PDF with Custom Margins
//
// Loads an existing PDF, sets page margins, creates a level‑1 heading with Arabic numbering,
// applies font styling, inserts it on the first page, and saves the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure page margins (values in points)
            doc.PageInfo.Margin = new MarginInfo
            {
                Top    = 50,   // top margin
                Bottom = 50,   // bottom margin
                Left   = 40,   // left margin
                Right  = 40    // right margin
            };

            // Create a heading (level 1) with numbering
            Heading heading = new Heading(1)
            {
                Text = "Chapter 1: Introduction",
                IsAutoSequence = true,
                // Use the correct enum value for decimal (Arabic) numbering
                Style = NumberingStyle.NumeralsArabic
                // NumberingStartIndex is not a valid property and has been removed
            };

            // Apply font styling to the heading
            heading.TextState.Font = FontRepository.FindFont("Arial");
            heading.TextState.FontSize = 24;
            heading.TextState.FontStyle = FontStyles.Bold;

            // Insert the heading at the beginning of the first page (pages are 1‑based)
            doc.Pages[1].Paragraphs.Add(heading);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
