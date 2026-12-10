// Create PDF with Uniform Margins and Heading in Floating Box
//
// Demonstrates creating a PDF, applying the same margins to all pages, adding a heading inside an
// absolute‑positioned floating box, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath)) ?? Directory.GetCurrentDirectory();
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Set uniform margins for all pages (in points)
            doc.PageInfo.Margin = new MarginInfo
            {
                Top    = 50,
                Bottom = 50,
                Left   = 50,
                Right  = 50
            };

            // Add a single page (the first page will inherit the margins set above)
            Page page = doc.Pages.Add();

            // Define a rectangle for the floating box (lower‑left and upper‑right coordinates)
            // Aspose.Pdf.Rectangle uses the PDF coordinate system (origin at lower‑left).
            Aspose.Pdf.Rectangle boxRect = new Aspose.Pdf.Rectangle(100, 700, 500, 750);

            // Calculate width and height from the rectangle (cast from double to float)
            float boxWidth  = (float)(boxRect.URX - boxRect.LLX); // 500 - 100 = 400
            float boxHeight = (float)(boxRect.URY - boxRect.LLY); // 750 - 700 = 50

            // Create a floating box with the calculated size
            FloatingBox floatingBox = new FloatingBox(boxWidth, boxHeight)
            {
                // Position the box absolutely on the page
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = boxRect.LLX,
                // Top is measured from the top of the page, so we convert the PDF Y coordinate
                Top = (float)(page.PageInfo.Height - boxRect.URY)
            };

            // Create a heading text fragment
            TextFragment heading = new TextFragment("Document Heading");
            heading.TextState.FontSize = 20;
            heading.TextState.FontStyle = FontStyles.Bold;
            heading.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the heading directly to the floating box (Paragraphs collection accepts BaseParagraphs)
            floatingBox.Paragraphs.Add(heading);

            // Add the floating box to the page's content
            page.Paragraphs.Add(floatingBox);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}
