// Add FloatingBox with Background Image to PDF Page
//
// Demonstrates loading a PDF, creating a FloatingBox with a background image, positioning it at the
// top-left of page 4, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // FloatingBox resides in this namespace

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath = "border.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Background image not found: {imagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 4 exists (pages are 1‑based)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            Page page = doc.Pages[4];

            // Prepare the background image (must stay open until the document is saved)
            byte[] imgBytes = File.ReadAllBytes(imagePath);
            Image bgImage = new Image { ImageStream = new MemoryStream(imgBytes) };

            // Create a FloatingBox that covers the whole page
            // PageInfo.Width/Height are double – cast to float for the FloatingBox constructor
            float pageWidth = (float)page.PageInfo.Width;
            float pageHeight = (float)page.PageInfo.Height;
            FloatingBox floatingBox = new FloatingBox(pageWidth, pageHeight)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 0,
                Top = 0,
                BackgroundImage = bgImage
            };

            // Add the FloatingBox to the page's paragraphs collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FloatingBox added and saved to '{outputPath}'.");
    }
}
