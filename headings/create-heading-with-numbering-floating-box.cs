// Create Heading with Numbering in a Floating Box and Set Page Margins
//
// Shows how to set page margins, add a floating box, insert a level‑1 heading with automatic Arabic
// numbering, and save the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page first – a newly created Document does not contain any pages.
            Page page = doc.Pages.Add();

            // Set page margins (left, right, top, bottom) in points
            page.PageInfo.Margin = new MarginInfo(50, 50, 50, 50);

            // -------------------------------------------------
            // Create a floating box that will hold the heading
            // -------------------------------------------------
            // Width = 400 points, Height = 100 points
            FloatingBox floatingBox = new FloatingBox(400, 100)
            {
                // Center the box horizontally and place it near the top
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Top,
                // Optional: add a light gray background for visual reference
                BackgroundColor = Color.FromRgb(0.9, 0.9, 0.9)
            };

            // -------------------------------------------------
            // Insert a heading with a chosen NumberingStyle
            // -------------------------------------------------
            // Create a heading (level 1) and enable automatic numbering
            Heading heading = new Heading(1);
            heading.Text = "Chapter 1 – Introduction";
            heading.IsAutoSequence = true;
            // Use Arabic (decimal) numbering style
            heading.Style = NumberingStyle.NumeralsArabic;
            // Configure visual appearance via the existing TextState instance
            heading.TextState.FontSize = 24;
            heading.TextState.FontStyle = FontStyles.Bold;
            heading.TextState.Font = FontRepository.FindFont("Arial");

            // Add the heading to the floating box
            floatingBox.Paragraphs.Add(heading);

            // Add the floating box to the page's paragraphs collection
            page.Paragraphs.Add(floatingBox);

            // Save the PDF; the using block ensures the document stays alive until Save completes
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
