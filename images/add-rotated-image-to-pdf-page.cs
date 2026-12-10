// Add Rotated Image to PDF Page
//
// Demonstrates loading a PDF, placing an image on page 12, rotating it 45 degrees with an
// ImageStamp, and saving the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath = "image.jpg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 12 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document has fewer than 12 pages.");
                return;
            }

            // Create an ImageStamp for the image to be placed
            ImageStamp imgStamp = new ImageStamp(imagePath)
            {
                // Position the lower‑left corner of the stamp
                XIndent = 100,
                YIndent = 100,
                // Rotate the stamp 45 degrees clockwise using RotateAngle (float)
                RotateAngle = 45f
            };

            // Add the stamp to page 12
            doc.Pages[12].AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image added to page 12 and saved as '{outputPath}'.");
    }
}
