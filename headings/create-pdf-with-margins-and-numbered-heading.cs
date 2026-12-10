// Create PDF with Margins and Numbered Heading
//
// Demonstrates how to create a PDF, set left and right margins, add a level‑1 heading with
// automatic Arabic numeral numbering, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Configure left and right margins (points)
            doc.PageInfo.Margin = new MarginInfo
            {
                Left = 50,   // ~0.7 inch
                Right = 50   // ~0.7 inch
            };

            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a heading paragraph with numbering style
            // Use the core Heading class – there is no Paragraph class in Aspose.Pdf.
            // NumberingStyle uses the full enum names; Decimal is not a member.
            Heading heading = new Heading(1) // level 1 heading
            {
                Text = "Chapter 1: Introduction",
                IsAutoSequence = true,               // enable automatic numbering
                Style = NumberingStyle.NumeralsArabic, // decimal numbering (1., 2., ...)
                Margin = new MarginInfo { Top = 20, Bottom = 10 }
            };

            // Apply visual formatting to the heading
            heading.TextState.FontSize = 18;
            heading.TextState.FontStyle = FontStyles.Bold;

            // Add the heading to the page
            page.Paragraphs.Add(heading);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
