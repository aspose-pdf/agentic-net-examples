// Create PDF with Custom Page Height and Image Banner
//
// Demonstrates how to create a new PDF, set the page height to 700 points, insert a JPEG banner
// image, and save the document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "banner.jpg";
        const string outputPath = "height700.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Set the page height to 700 points (width remains default)
            page.PageInfo.Height = 700;

            // Add the banner image to the page
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                Image img = new Image
                {
                    ImageStream = imgStream
                };
                page.Paragraphs.Add(img);
            }

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}