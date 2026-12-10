// Create PDF with Headings and Custom Numbering Styles
//
// Demonstrates how to instantiate an Aspose.Pdf.Document, set left and right margins, add headings
// with different NumberingStyle values, and save the PDF.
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

        // Document must be disposed deterministically
        using (Document doc = new Document())
        {
            // Configure left and right margins (points)
            doc.PageInfo.Margin.Left = 50;
            doc.PageInfo.Margin.Right = 50;

            // Ensure there is at least one page to add content
            Page page = doc.Pages.Add();

            // First heading: Decimal (Arabic) numbering style
            Heading heading1 = new Heading(1)
            {
                Text = "First Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsArabic // e.g., 1., 2., …
            };
            page.Paragraphs.Add(heading1);

            // Second heading: Upper Roman numbering style
            Heading heading2 = new Heading(1)
            {
                Text = "Second Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsRomanUppercase // e.g., I., II., …
            };
            page.Paragraphs.Add(heading2);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
