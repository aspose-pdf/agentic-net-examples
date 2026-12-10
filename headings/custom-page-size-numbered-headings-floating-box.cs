// Custom Page Size with Numbered Headings and Floating Box
//
// The example creates a PDF with a custom page size, adds a level‑1 heading using Arabic numeral
// numbering, and places a level‑2 heading with Roman numeral numbering inside an absolute
// positioned floating box.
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

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Set a custom page size (width: 600 points, height: 800 points)
            page.SetPageSize(600, 800);

            // -------------------------------------------------
            // Add a heading with hierarchical numbering
            // -------------------------------------------------
            var heading = new Heading(1) // level 1 heading
            {
                Text = "Main Heading",
                IsAutoSequence = true,
                // Use the Style property to define the numbering format
                Style = NumberingStyle.NumeralsArabic // 1., 2., ...
                // NumberingStartIndex defaults to 1, so it can be omitted
            };
            // TextState is read‑only; modify its members instead of replacing the object
            heading.TextState.FontSize = 20;
            heading.TextState.FontStyle = FontStyles.Bold;
            page.Paragraphs.Add(heading);

            // -------------------------------------------------
            // Create a floating box and place another heading inside it
            // -------------------------------------------------
            var box = new FloatingBox(500, 150) // width, height
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 50,
                Top = 600, // distance from the top of the page
                BackgroundColor = Color.LightGray
            };

            var innerHeading = new Heading(2) // level 2 heading inside the box
            {
                Text = "Box Heading",
                IsAutoSequence = true,
                // Use the Style property for Roman numeral numbering
                Style = NumberingStyle.NumeralsRomanUppercase // I., II., ...
            };
            innerHeading.TextState.FontSize = 16;
            innerHeading.TextState.FontStyle = FontStyles.Bold | FontStyles.Italic;

            box.Paragraphs.Add(innerHeading);
            page.Paragraphs.Add(box);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
