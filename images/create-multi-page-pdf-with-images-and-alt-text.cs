// Create Multi-Page PDF with Images and Alt Text
//
// Demonstrates how to generate a three-page PDF, add a distinct image to each page, set alternative
// text for accessibility, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths to the three image files (ensure they exist)
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };
        // Corresponding alternate texts for each image
        string[] altTexts = { "First page illustration", "Second page diagram", "Third page photograph" };
        // Output PDF file
        const string outputPdf = "ThreePageDocument.pdf";

        // Verify that all image files are present
        for (int i = 0; i < imagePaths.Length; i++)
        {
            if (!File.Exists(imagePaths[i]))
            {
                Console.Error.WriteLine($"Image not found: {imagePaths[i]}");
                return;
            }
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add three pages to the document
            for (int pageIndex = 0; pageIndex < 3; pageIndex++)
            {
                // Add a new page (pages are 1‑based)
                Page page = doc.Pages.Add();

                // Load the image from file and add it to the page resources
                using (FileStream imgStream = File.OpenRead(imagePaths[pageIndex]))
                {
                    // Add returns the resource name (string). Retrieve the XImage via the name.
                    string imgName = page.Resources.Images.Add(imgStream);
                    XImage img = page.Resources.Images[imgName];
                    // Set alternate text for accessibility
                    img.TrySetAlternativeText(altTexts[pageIndex], page);
                }
            }

            // Save the PDF to disk
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF created successfully: {outputPdf}");
    }
}
