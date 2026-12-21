// Add Same Image to Multiple PDF Pages
//
// Shows how to create a PDF, add four pages, place the same GIF image on each page, and save the
// result.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "logo.gif";
        const string outputPath = "logoEachPage.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add four pages to the document
            for (int i = 0; i < 4; i++)
            {
                doc.Pages.Add();
            }

            // Place the same image on each page
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++) // 1‑based indexing
            {
                Page page = doc.Pages[pageIndex];

                // Load the image from file stream
                using (FileStream imgStream = File.OpenRead(imagePath))
                {
                    // Create an Image object that references the stream
                    Image img = new Image
                    {
                        ImageStream = imgStream,
                        // Optional: set image dimensions or scaling if needed
                        // Width = 100,
                        // Height = 100
                    };

                    // Add the image to the page's paragraph collection
                    page.Paragraphs.Add(img);
                }
            }

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved to '{outputPath}'.");
    }
}