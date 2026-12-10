// Create PDF with Custom Heading Numbering Styles
//
// Shows how to set page margins, add headings with different NumberingStyle values (decimal,
// upper‑roman, lower‑letter), and save the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Paths (adjust as needed)
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Configure page margins (values are in points)
            doc.PageInfo.Margin = new MarginInfo
            {
                Top = 50,
                Bottom = 50,
                Left = 40,
                Right = 40
            };

            // Add a single page (Aspose.Pdf creates the first page automatically,
            // but we add explicitly to demonstrate usage)
            Page page = doc.Pages.Add();

            // First heading – Decimal numbering (1., 2., 3.)
            Heading heading1 = new Heading(1)
            {
                Text = "First Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsArabic // decimal numbering
            };
            heading1.TextState.FontSize = 16;
            heading1.TextState.FontStyle = FontStyles.Bold;
            page.Paragraphs.Add(heading1);

            // Second heading – Upper Roman numbering (I., II., III.)
            Heading heading2 = new Heading(1)
            {
                Text = "Second Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsRomanUppercase // upper‑roman numbering
            };
            heading2.TextState.FontSize = 16;
            heading2.TextState.FontStyle = FontStyles.Bold;
            page.Paragraphs.Add(heading2);

            // Third heading – Lower Letter numbering (a., b., c.)
            Heading heading3 = new Heading(1)
            {
                Text = "Third Heading",
                IsAutoSequence = true,
                Style = NumberingStyle.LettersLowercase // lower‑letter numbering
            };
            heading3.TextState.FontSize = 16;
            heading3.TextState.FontStyle = FontStyles.Bold;
            page.Paragraphs.Add(heading3);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}
