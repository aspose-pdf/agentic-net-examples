// Create PDF with Heading and Margin-Aligned Floating Box
//
// Demonstrates how to generate a PDF, set uniform page margins, add an automatically numbered
// heading, and place a floating text box (TextStamp) that aligns with those margins.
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

        using (Document doc = new Document())
        {
            // Add a new page
            Page page = doc.Pages.Add();

            // Set page margins (1 inch = 72 points) using MarginInfo
            page.PageInfo.Margin = new MarginInfo(72, 72, 72, 72);

            // Add a heading with automatic numbering (decimal style)
            Heading heading = new Heading(1)
            {
                IsAutoSequence = true,
                // In current Aspose.Pdf API the numbering style is set via the Style property
                Style = NumberingStyle.NumeralsArabic // decimal numbering
            };
            heading.Segments.Add(new TextSegment("Heading Title"));
            heading.TextState.FontSize = 20;
            heading.TextState.Font = FontRepository.FindFont("Arial");
            page.Paragraphs.Add(heading);

            // Create a floating text box that respects the same margins.
            // TextStamp is a floating annotation positioned by XIndent/YIndent.
            TextStamp boxStamp = new TextStamp("This is a floating box that aligns with page margins.")
            {
                // Position the stamp inside the margins
                XIndent = page.PageInfo.Margin.Left,
                YIndent = page.PageInfo.Margin.Bottom
            };
            // Configure the visual appearance via the existing TextState object
            boxStamp.TextState.FontSize = 12;
            boxStamp.TextState.Font = FontRepository.FindFont("Arial");
            boxStamp.TextState.ForegroundColor = Color.Black;
            // Note: TextStamp does not expose Border or BackgroundColor properties in the core API.

            // Add the stamp to the page
            page.AddStamp(boxStamp);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
