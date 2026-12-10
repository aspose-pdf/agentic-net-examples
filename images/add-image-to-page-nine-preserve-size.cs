// Add Image to Page Nine While Preserving Original Dimensions
//
// Demonstrates loading a PDF, ensuring it has at least nine pages, retrieving the original pixel
// size of an image, creating a matching rectangle, and inserting the image onto page nine before
// saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPdfPath = "output.pdf";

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 9 pages
            if (doc.Pages.Count < 9)
            {
                for (int i = doc.Pages.Count + 1; i <= 9; i++)
                {
                    doc.Pages.Add(); // adds a blank page
                }
            }

            // Get page nine (1‑based indexing)
            Page pageNine = doc.Pages[9];

            // Load the image with System.Drawing to obtain its original dimensions (pixels)
            double imgWidth, imgHeight;
            using (System.Drawing.Image sysImg = System.Drawing.Image.FromFile(imagePath))
            {
                // Aspose.Pdf uses points (1/72 inch). For a simple preserve‑size scenario we can treat
                // pixel values as points; for a true size conversion you would need DPI information.
                imgWidth = sysImg.Width;
                imgHeight = sysImg.Height;
            }

            // Define a rectangle that preserves the original width and height.
            // Lower‑left corner at (0,0); upper‑right corner at (width, height)
            var rect = new Aspose.Pdf.Rectangle(0, 0, imgWidth, imgHeight);

            // Add the image to the page using the rectangle.
            pageNine.AddImage(imagePath, rect);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added to page 9 and saved as '{outputPdfPath}'.");
    }
}
