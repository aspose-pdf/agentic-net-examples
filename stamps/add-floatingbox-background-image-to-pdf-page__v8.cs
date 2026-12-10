// Add FloatingBox with Background Image to PDF Page
//
// Demonstrates loading a PDF, creating a 400×500 FloatingBox with a background image, adding it to
// page 4, and saving the modified document.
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
        const string imagePath = "fullpage.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Open the image stream once and keep it alive until the document is saved
        using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 4 pages (1‑based indexing)
                if (doc.Pages.Count < 4)
                {
                    Console.Error.WriteLine("The document does not contain a page 4.");
                    return;
                }

                // Get page 4
                Page page = doc.Pages[4];

                // Create the background image for the FloatingBox
                Image bgImage = new Image { ImageStream = imgStream };

                // Create a FloatingBox with the required size and background image
                FloatingBox floatingBox = new FloatingBox
                {
                    Width = 400,               // Width in points
                    Height = 500,              // Height in points
                    BackgroundImage = bgImage // Set background image
                };

                // Add the FloatingBox to the page's paragraphs collection (FloatingBox is a paragraph, not an annotation)
                page.Paragraphs.Add(floatingBox);

                // Save the modified PDF
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"FloatingBox added and saved to '{outputPath}'.");
    }
}
