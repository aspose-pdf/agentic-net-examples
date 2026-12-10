// Add Headings with Different Numbering Styles to PDF
//
// Demonstrates how to add a new page, set its margins, and insert three headings each using a
// distinct NumberingStyle, then save the PDF.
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
            // Add a new page
            Page page = doc.Pages.Add();

            // Set page margins (values are in points)
            page.PageInfo.Margin = new MarginInfo
            {
                Top = 50,
                Bottom = 50,
                Left = 50,
                Right = 50
            };

            // Helper to create a heading with a specific NumberingStyle
            Heading CreateHeading(string text, NumberingStyle style, int size = 24)
            {
                // Level 1 heading (you can change the level if needed)
                Heading heading = new Heading(1)
                {
                    Text = text,
                    IsAutoSequence = true, // enable automatic numbering
                    Style = style // set numbering style
                };
                heading.TextState.FontSize = size;
                heading.TextState.FontStyle = FontStyles.Bold;
                return heading;
            }

            // Insert three headings with different numbering styles
            page.Paragraphs.Add(CreateHeading("First Heading", NumberingStyle.NumeralsArabic));
            page.Paragraphs.Add(CreateHeading("Second Heading", NumberingStyle.NumeralsRomanUppercase));
            page.Paragraphs.Add(CreateHeading("Third Heading", NumberingStyle.LettersLowercase));

            // Save the document (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
