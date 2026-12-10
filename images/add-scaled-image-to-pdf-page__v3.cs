// Add Scaled Image to PDF Page
//
// Loads a PDF, inserts a PNG image onto the first page with 50% scaling, and saves the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath = "logo.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Choose the page where the image will be placed (first page in this example).
            Page page = doc.Pages[1];

            // Create an Image object and load the image from a file path.
            Image img = new Image
            {
                // Load image from file.
                File = imagePath,

                // Scale the image to 50% of its original size.
                ImageScale = 0.5f,

                // Place the image as an independent paragraph (not inline with text).
                IsInLineParagraph = false,

                // Optional: set alignment and margins if a specific position is required.
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new MarginInfo { Left = 0, Top = 0 }
            };

            // Add the image to the page's content.
            page.Paragraphs.Add(img);

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image placed and PDF saved to '{outputPdfPath}'.");
    }
}
