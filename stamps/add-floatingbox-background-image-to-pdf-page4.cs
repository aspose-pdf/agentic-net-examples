// Add FloatingBox with Background Image to PDF Page 4
//
// The example opens an existing PDF, creates a 300 × 400 FloatingBox with a background image,
// positions it absolutely on page 4, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for ParagraphPositioningMode enum

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath = "banner.png";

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

        // Open the image stream first and keep it alive until the document is saved
        using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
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

            // Create the Image object using the parameter‑less constructor and assign the stream
            Image bgImg = new Image
            {
                ImageStream = imgStream
            };

            // Create the FloatingBox – width = 300, height = 400
            FloatingBox box = new FloatingBox(300, 400)
            {
                // Position the box absolutely on the page
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 50,               // distance from the left edge of the page
                Top = 500,               // distance from the top edge of the page
                BackgroundImage = bgImg // assign the prepared image
            };

            // Add the FloatingBox to the page's content.
            page.Paragraphs.Add(box);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with FloatingBox to '{outputPath}'.");
    }
}
