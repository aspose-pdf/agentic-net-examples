// Add FloatingBox with Background Image to PDF Page
//
// Loads a PDF, creates a 250 × 250 FloatingBox with a background image, places it on page 4, and
// saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for FloatingBox and related drawing types

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath = "logo_large.png";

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
            // Ensure the document has at least 4 pages (1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document does not contain a page 4.");
                return;
            }

            // Get page 4
            Page page = doc.Pages[4];

            // Load the background image into an Aspose.Pdf.Image instance.
            // Use a MemoryStream so the stream stays open until the document is saved.
            byte[] imgBytes = File.ReadAllBytes(imagePath);
            Aspose.Pdf.Image bgImage = new Aspose.Pdf.Image
            {
                ImageStream = new MemoryStream(imgBytes)
            };

            // Create a FloatingBox of size 250x250 and assign the background image.
            FloatingBox floatingBox = new FloatingBox(250f, 250f)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 0,
                Top = 0,
                BackgroundImage = bgImage
            };

            // Add the FloatingBox to the page's content.
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with FloatingBox to '{outputPath}'.");
    }
}
