// Create PDF with Heading and Custom Margins
//
// Shows how to create a PDF document, set page margins, add a centered bold heading using a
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
        const string outputPath = "output.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (var doc = new Document())
        {
            // Set page margins: left, right, top, bottom (points)
            doc.PageInfo.Margin = new MarginInfo(50, 50, 50, 50);

            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a heading using a TextFragment (Aspose.Pdf core API).
            // Aspose.Pdf does not provide a dedicated HeadingFragment class in the core library,
            // so we use TextFragment and style it as a heading.
            var heading = new TextFragment("Sample Heading");
            heading.TextState.Font = FontRepository.FindFont("Helvetica");
            heading.TextState.FontSize = 24;               // typical heading size
            heading.TextState.FontStyle = FontStyles.Bold; // bold heading
            heading.HorizontalAlignment = HorizontalAlignment.Center;

            // Add the heading to the page's paragraph collection.
            page.Paragraphs.Add(heading);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
