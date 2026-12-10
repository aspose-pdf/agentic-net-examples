// Add FloatingBox with Background Image to PDF Page
//
// Demonstrates loading a PDF, creating a FloatingBox with a background image, placing it on page 4,
// and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for Image class

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string bgImagePath = "background.jpg";

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(bgImagePath))
        {
            Console.Error.WriteLine($"Background image not found: {bgImagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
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

            // Create an Aspose.Pdf.Image from the background file stream
            Image bgImage;
            using (FileStream imgStream = File.OpenRead(bgImagePath))
            {
                bgImage = new Image { ImageStream = imgStream };
                // Note: the Image object copies the stream data, so we can close the stream after creation
            }

            // Create a FloatingBox with the required size and background image
            FloatingBox floatingBox = new FloatingBox
            {
                Width = 250,                     // Width in points
                Height = 350,                    // Height in points
                BackgroundImage = bgImage
            };

            // Add the FloatingBox to the page's content collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with FloatingBox to '{outputPath}'.");
    }
}
