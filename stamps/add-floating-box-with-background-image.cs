// Add Floating Box with Background Image to PDF Page
//
// Demonstrates loading a PDF, creating a FloatingBox with a background image, positioning it at
// (12,12) on page 4, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath = "logo_transparent.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // Create the floating box and set its properties
            FloatingBox floatingBox = new FloatingBox
            {
                // BackgroundImage expects an Aspose.Pdf.Image instance
                BackgroundImage = new Image { File = imagePath },
                // Optional size – adjust as needed
                Width = 120,
                Height = 60,
                // Position the box absolutely at (12,12) from the top‑left corner of the page
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 12,
                Top = 12
            };

            // Add the floating box to page 4 (as a paragraph element, not an annotation)
            Page page = doc.Pages[4];
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with floating box to '{outputPath}'.");
    }
}
