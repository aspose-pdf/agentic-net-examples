// Create PDF Page with Flate‑Compressed Image using ConcatenateMatrix
//
// The example creates a new PDF document, embeds a PNG image using Flate compression, positions it
// with a transformation matrix via ConcatenateMatrix, draws it with the Do operator, and saves the
// result as FlateImagePage.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string imagePath = "sample.png";          // source image file
        const string outputPath = "FlateImagePage.pdf"; // result PDF

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document and a single page
        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Load the image into the page resources with Flate compression
            string imageName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Use the overload that accepts a filter type
                imageName = page.Resources.Images.Add(imgStream, ImageFilterType.Flate);
            }

            // Retrieve the XImage object (optional, only needed for size information)
            XImage img = page.Resources.Images[imageName];

            // Position the image using a transformation matrix (scale 200x200 points)
            double width = img.Width;   // original image width in points
            double height = img.Height; // original image height in points
            double scaleX = 200.0 / width;
            double scaleY = 200.0 / height;
            double translateX = 50;   // left margin
            double translateY = 700;  // top margin (PDF origin is bottom‑left)

            // ConcatenateMatrix a b c d e f  (a=scaleX, d=scaleY, e=translateX, f=translateY)
            page.Contents.Add(new ConcatenateMatrix(scaleX, 0, 0, scaleY, translateX, translateY));

            // Draw the image (Do operator) using the resource name
            page.Contents.Add(new Do(imageName));

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
