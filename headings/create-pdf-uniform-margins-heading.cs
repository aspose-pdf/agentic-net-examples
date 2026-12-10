// Create PDF with Uniform Margins and Heading
//
// Demonstrates how to create a PDF document, set uniform page margins, add a heading using a
// TextFragment, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "heading.pdf";

        using (Document doc = new Document())
        {
            // Set uniform page margins (50 points on each side)
            doc.PageInfo.Margin = new MarginInfo
            {
                Top = 50,
                Bottom = 50,
                Left = 50,
                Right = 50
            };

            // Add a page to the document before adding any content
            Page page = doc.Pages.Add();

            // Create a heading text fragment
            TextFragment heading = new TextFragment("Chapter 1: Introduction")
            {
                TextState =
                {
                    Font = FontRepository.FindFont("Arial"),
                    FontSize = 24,
                    FontStyle = FontStyles.Bold
                }
            };

            // Add the heading to the page
            page.Paragraphs.Add(heading);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
