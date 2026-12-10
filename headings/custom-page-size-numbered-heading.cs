// Create PDF with Custom Page Size and Numbered Heading
//
// Demonstrates how to create a PDF, set custom page dimensions, add a level‑1 heading with
// automatic Arabic numbering, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TextSegment, NumberingStyle, Position, Heading

class Program
{
    static void Main()
    {
        const string outputPath = "custom_page.pdf";

        // Ensure the output directory exists
        string outDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            Directory.CreateDirectory(outDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page and set custom dimensions (e.g., 8.5 x 11 inches in points)
            // 1 inch = 72 points
            const double widthInches = 8.5;
            const double heightInches = 11.0;
            Page page = doc.Pages.Add();
            page.PageInfo.Width = widthInches * 72.0;   // 612 points
            page.PageInfo.Height = heightInches * 72.0; // 792 points

            // Create a heading (level 1) for the page
            Heading heading = new Heading(1)
            {
                // Enable automatic numbering and set the numbering style
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsArabic
            };

            // Create a text segment that will hold the heading text
            TextSegment segment = new TextSegment("Chapter 1: Introduction");

            // Optional: style the segment (font size, bold, etc.)
            segment.TextState.FontSize = 24;
            segment.TextState.FontStyle = FontStyles.Bold;
            segment.TextState.Font = FontRepository.FindFont("Arial");

            // Add the segment to the heading
            heading.Segments.Add(segment);

            // Position the heading near the top of the page (1‑inch margin)
            heading.Position = new Position(72, page.PageInfo.Height - 72);

            // Add the heading to the page's paragraph collection
            page.Paragraphs.Add(heading);

            // Save the document (PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
