// Create PDF with Floating Box and Numbered Heading
//
// The example creates a PDF document, adds an absolute positioned floating box with internal
// margins, places a level‑1 heading inside it, enables automatic Arabic numeral numbering, and
// saves the file.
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

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Define the rectangle for the floating box (llx, lly, urx, ury)
            float llx = 100f, lly = 500f, urx = 400f, ury = 700f;
            float boxWidth = urx - llx;
            float boxHeight = ury - lly;

            // Create a floating box (absolute positioned paragraph)
            FloatingBox floatingBox = new FloatingBox(boxWidth, boxHeight)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = llx,
                // Top is measured from the top of the page, so we convert the Y coordinate.
                Top = page.PageInfo.Height - ury,
                BackgroundColor = Color.FromArgb(255, 240, 240, 240),
                Border = new BorderInfo(BorderSide.All, 0.5f, Color.Black),
                // Internal margins of the box
                Margin = new MarginInfo(10, 10, 10, 10)
            };

            // Create a heading (not a TextFragment) and assign a numbering style
            Heading heading = new Heading(1) // level 1 heading
            {
                IsAutoSequence = true,                     // enable automatic numbering
                Style = NumberingStyle.NumeralsArabic      // Arabic numerals (1,2,3,...)
            };
            // Add the visible text for the heading
            TextSegment segment = new TextSegment("Introduction");
            segment.TextState.Font = FontRepository.FindFont("Arial");
            segment.TextState.FontSize = 16;
            heading.Segments.Add(segment);

            // Add the heading to the floating box
            floatingBox.Paragraphs.Add(heading);

            // Add the floating box to the page
            page.Paragraphs.Add(floatingBox);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}
