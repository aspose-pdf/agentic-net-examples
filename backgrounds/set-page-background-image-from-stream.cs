// Set Page Background Image from Stream
//
// Demonstrates how to create a PDF, add a page, assign a background image using an image stream,
// and save the document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the background image file
        const string imagePath = "background.jpg";
        // Output PDF file path
        const string outputPdf = "output.pdf";

        // Ensure the image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Open the image stream; keep it alive until the document is saved
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Add a new page to the document
                Page page = doc.Pages.Add();

                // Set the page background image from the stream
                Image bgImage = new Image { ImageStream = imgStream };
                page.BackgroundImage = bgImage;

                // Save the PDF; the stream remains valid during this call
                doc.Save(outputPdf);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
