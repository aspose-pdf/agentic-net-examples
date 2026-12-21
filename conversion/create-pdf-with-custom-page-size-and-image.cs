// Create PDF with Custom Page Size and Add Image
//
// Demonstrates how to create a new PDF, set a custom page size (600 × 800 points), insert an image,
// and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "sample.jpg";
        const string outputPath = "sizedpage.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page
            Page page = doc.Pages.Add();

            // Set custom page size (width 600 points, height 800 points)
            page.PageInfo.Width = 600;
            page.PageInfo.Height = 800;

            // Add the image to the page
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                Image img = new Image
                {
                    ImageStream = imgStream
                    // Optional: set image dimensions or position here
                    // FixWidth = 200;
                    // FixHeight = 200;
                };
                page.Paragraphs.Add(img);
            }

            // Save the PDF (extension .pdf ensures PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}