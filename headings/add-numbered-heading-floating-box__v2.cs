// Add Numbered Heading Inside a Floating Box to PDF
//
// Shows how to create a PDF, place a floating box at an absolute position, add a heading with
// Arabic numbering style, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a floating box with explicit width and height.
            // Position it absolutely on the page (left = 50, top = 800).
            FloatingBox floatingBox = new FloatingBox(500f, 100f)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 50f,
                Top = 800f
            };

            // Create a heading and apply a decimal (Arabic) numbering style.
            Heading heading = new Heading(1)
            {
                Text = "Chapter 1: Introduction",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsArabic // decimal numbering
            };

            // Add the heading to the floating box
            floatingBox.Paragraphs.Add(heading);

            // Add the floating box to the page
            page.Paragraphs.Add(floatingBox);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
