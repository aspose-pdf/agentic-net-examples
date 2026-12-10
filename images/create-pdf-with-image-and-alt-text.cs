// Create PDF with Image and Alternative Text
//
// Shows how to create a PDF, add a page, insert an image, set its alternative (alt) text for
// accessibility, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";
        const string imagePath  = "image.jpg";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create an Image object and load the image file
            Image img = new Image
            {
                ImageStream = File.OpenRead(imagePath),
                // Size of the image in the PDF
                FixWidth  = 200,
                FixHeight = 150,
                // Positioning – the Image class does not expose Left/Bottom. Use alignment instead.
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center
            };

            // Add the image to the page's content
            page.Paragraphs.Add(img);

            // Set alternative text for the image (accessibility)
            // After adding, the image is stored in the page's resource collection
            foreach (XImage resImg in page.Resources.Images)
            {
                // The method returns true if the alt text was set successfully
                resImg.TrySetAlternativeText("Sample description of the image", page);
            }

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}
