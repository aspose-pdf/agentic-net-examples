// Create PDF with Fixed Height Image
//
// Shows how to create a PDF, add a page, insert an image with a fixed height of 200 points, and
// save the document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "portrait.png";
        const string outputPath = "height200.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        using (Document doc = new Document())
        {
            // Add a new blank page
            Page page = doc.Pages.Add();

            // Create an Image object and set its fixed height to 200 points
            Image img = new Image
            {
                FixHeight = 200 // height in points
            };

            // Load the image file into the Image object
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                img.ImageStream = imgStream;
                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(img);
            }

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}