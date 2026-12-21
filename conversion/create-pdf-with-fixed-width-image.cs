// Add Fixed-Width Image to PDF
//
// Demonstrates creating a new PDF, adding a page, inserting an image with a fixed width of 150
// points, and saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "photo.jpg";
        const string outputPath = "width150.pdf";

        // Verify that the source image exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Open the image file stream; keep it open until the document is saved
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Instantiate an Aspose.Pdf.Image and configure its properties
                Image img = new Image
                {
                    // Set the fixed width to 150 points (1 point = 1/72 inch)
                    FixWidth = 150,
                    ImageStream = imgStream
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(img);
            }

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}