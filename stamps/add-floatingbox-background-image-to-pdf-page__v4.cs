// Add FloatingBox with Background Image to PDF Page
//
// Demonstrates loading a PDF, creating a 350×350 FloatingBox with a background image, placing it on
// page 4, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string backgroundPath = "pattern.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(backgroundPath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Get page 4 (1‑based indexing)
            Page page4 = doc.Pages[4];

            // Load the background image into an Aspose.Pdf.Drawing.Image via ImageStream
            // The stream must stay alive until the document is saved, so we keep it in scope.
            using (MemoryStream imgStream = new MemoryStream(File.ReadAllBytes(backgroundPath)))
            {
                Image bgImage = new Image { ImageStream = imgStream };

                // Create a FloatingBox, set its size and background image
                FloatingBox box = new FloatingBox
                {
                    Width = 350,
                    Height = 350,
                    BackgroundImage = bgImage
                };

                // Add the FloatingBox to page 4
                page4.Paragraphs.Add(box);

                // Save the modified PDF while the image stream is still open
                doc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"FloatingBox added and saved to '{outputPdfPath}'.");
    }
}
