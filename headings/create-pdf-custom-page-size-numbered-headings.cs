// Create PDF with Custom Page Size and Numbered Headings
//
// Demonstrates how to create a PDF, set custom page dimensions, add headings with different
// numbering styles, and save the document.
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
            // Add a new blank page (the document starts with no pages in evaluation mode)
            Page page = doc.Pages.Add();

            // Set custom page dimensions (e.g., 600x800 points)
            page.PageInfo.Width = 600;
            page.PageInfo.Height = 800;

            // First heading: Level 1 with Arabic numbering (1., 2., …)
            Heading heading1 = new Heading(1)
            {
                Text = "Chapter One",
                IsAutoSequence = true,
                // Use the Style property to assign a NumberingStyle enum value
                Style = NumberingStyle.NumeralsArabic
            };
            page.Paragraphs.Add(heading1);

            // Add some spacing after the first heading
            page.Paragraphs.Add(new TextFragment("\n"));

            // Second heading: Level 2 with Upper Roman numbering (I., II., …)
            Heading heading2 = new Heading(2)
            {
                Text = "Section A",
                IsAutoSequence = true,
                Style = NumberingStyle.NumeralsRomanUppercase
            };
            page.Paragraphs.Add(heading2);

            // Save the PDF (Document.Save writes PDF regardless of extension)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}
