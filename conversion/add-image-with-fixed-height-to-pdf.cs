// Add Image with Fixed Height to PDF
//
// Demonstrates creating a PDF, adding a page, embedding an image from a file stream, fixing its
// height to 150 points, and saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the image file to embed
        const string imagePath = "image.jpg";

        // Verify the image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Open the image file as a stream and keep it open until the document is saved
        using (FileStream imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
        {
            // Create a new PDF document
            using (Document doc = new Document())
            {
                // Add a new blank page to the document
                Page page = doc.Pages.Add();

                // Create an Image object, assign the stream, and fix its height to 150 points
                Image img = new Image
                {
                    ImageStream = imgStream,
                    FixHeight = 150 // Height in points (1 point = 1/72 inch)
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(img);

                // Save the resulting PDF
                doc.Save("heightAfterFile.pdf");
            }
        }

        Console.WriteLine("PDF created and saved as 'heightAfterFile.pdf'.");
    }
}
