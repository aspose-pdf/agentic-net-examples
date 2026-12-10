// Add Image with Alt Text to PDF Page Four
//
// Shows how to insert a regular image onto the fourth page of an existing PDF, assign alternative
// text for accessibility, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath     = "image.jpg";
        const string altText       = "Description of the added image";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least four pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The PDF has fewer than 4 pages.");
                return;
            }

            // Get page four (1‑based indexing)
            Page pageFour = doc.Pages[4];

            // Add the image to the page resources and obtain the XImage object
            XImage xImg;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Add returns the image name (string). Retrieve the XImage via the collection indexer.
                string imgName = pageFour.Resources.Images.Add(imgStream);
                xImg = pageFour.Resources.Images[pageFour.Resources.Images.Count]; // last added image

                // Reset stream position to reuse it for the paragraph image
                imgStream.Position = 0;
                // Create a paragraph‑level Image that references the same stream
                Image pdfImage = new Image { ImageStream = imgStream };
                pageFour.Paragraphs.Add(pdfImage);
            }

            // Assign alternative text to the image resource
            xImg.TrySetAlternativeText(altText, pageFour);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added to page 4 and saved as '{outputPdfPath}'.");
    }
}
