// Create PDF with Custom Page Width and Image
//
// Demonstrates how to create a new PDF, set the page width to 500 points, insert an image, and save
// the document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "icon.png";
        const string outputPath = "width500.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document and ensure proper disposal
        using (var doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Set the page width to 500 points (height remains default)
            page.PageInfo.Width = 500;

            // Insert the image onto the page using the core Image API (File or ImageStream)
            var img = new Image { File = imagePath };
            page.Paragraphs.Add(img);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}