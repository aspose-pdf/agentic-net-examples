// Create PDF with Custom Page Size and Numbered Headings
//
// Demonstrates how to create a PDF, set a custom page size and uniform margins, add headings with
// different numbering styles, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "custom_page.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page with a custom size (e.g., 600 x 800 points)
            Page page = doc.Pages.Add();
            page.SetPageSize(600, 800); // width, height in points

            // Set uniform margins (e.g., 50 points on all sides)
            page.PageInfo.Margin = new MarginInfo(50, 50, 50, 50);

            // First heading with decimal (Arabic) numbering style
            Heading heading1 = new Heading(1)
            {
                Text = "First Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsArabic // decimal numbering
            };
            // Optional: adjust visual appearance
            heading1.TextState.FontSize = 24;
            heading1.TextState.FontStyle = FontStyles.Bold;
            page.Paragraphs.Add(heading1);

            // Second heading with upper Roman numbering style
            Heading heading2 = new Heading(1)
            {
                Text = "Second Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsRomanUppercase // upper Roman numbering
            };
            heading2.TextState.FontSize = 20;
            heading2.TextState.FontStyle = FontStyles.Bold;
            page.Paragraphs.Add(heading2);

            // Save the document in PDF format
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
