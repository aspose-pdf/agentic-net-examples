// Add Footer Banner as Floating Box to PDF Page
//
// Demonstrates how to load a PDF, create a FloatingBox with a background image, position it on page
// 3, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string backgroundImagePath = "footer_banner.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(backgroundImagePath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundImagePath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Get page 3
            Page page = doc.Pages[3];

            // Prepare the background image for the floating box
            Image bgImage = new Image { File = backgroundImagePath };

            // Create and configure the floating box
            FloatingBox floatingBox = new FloatingBox();
            floatingBox.BackgroundImage = bgImage;
            floatingBox.PositioningMode = ParagraphPositioningMode.Absolute;
            floatingBox.Left = 0; // horizontal offset from the left edge
            // YIndent = 600 from the bottom edge → convert to Top coordinate (distance from top)
            floatingBox.Top = page.PageInfo.Height - 600;

            // Add the floating box to the page (as a paragraph)
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with floating box to '{outputPath}'.");
    }
}
