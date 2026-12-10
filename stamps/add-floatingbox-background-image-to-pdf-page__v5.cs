// Add FloatingBox with Background Image to PDF Page
//
// Shows how to load a PDF, create an absolutely positioned FloatingBox with a background image,
// place it on page 4, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath = "seal_small.png";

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

        // Open the image stream once and keep it alive until the document is saved
        using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 4 pages
                if (doc.Pages.Count < 4)
                {
                    Console.Error.WriteLine("The document does not contain a page 4.");
                    return;
                }

                // Get page 4 (Aspose.Pdf uses 1‑based indexing)
                Page page = doc.Pages[4];

                // Create an absolutely positioned FloatingBox of size 280x280
                FloatingBox box = new FloatingBox(280, 280)
                {
                    PositioningMode = ParagraphPositioningMode.Absolute,
                    Left = 0,
                    Top = 0
                };

                // Load the background image via ImageStream (parameterless ctor)
                Image bgImage = new Image { ImageStream = imgStream };
                box.BackgroundImage = bgImage;

                // Add the FloatingBox to the page's paragraph collection
                page.Paragraphs.Add(box);

                // Save the modified PDF
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved with FloatingBox to '{outputPath}'.");
    }
}
