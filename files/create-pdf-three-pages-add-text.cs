// Create PDF with Three Pages and Add Text
//
// Shows how to create a PDF document, add three pages, write 'Top', 'Middle', and 'Bottom' on each
// respective page, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "TopMiddleBottom.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add first page and write "Top"
            Page page1 = doc.Pages.Add();
            TextFragment topFragment = new TextFragment("Top")
            {
                Position = new Position(100, 700)
            };
            page1.Paragraphs.Add(topFragment);

            // Add second page and write "Middle"
            Page page2 = doc.Pages.Add();
            TextFragment middleFragment = new TextFragment("Middle")
            {
                Position = new Position(100, 700)
            };
            page2.Paragraphs.Add(middleFragment);

            // Add third page and write "Bottom"
            Page page3 = doc.Pages.Add();
            TextFragment bottomFragment = new TextFragment("Bottom")
            {
                Position = new Position(100, 700)
            };
            page3.Paragraphs.Add(bottomFragment);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
