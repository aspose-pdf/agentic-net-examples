// Add Image Stamp with Opacity and Rotation to PDF Page 3
//
// Loads a PDF, creates an ImageStamp from a PNG, sets its opacity to 50% and rotates it 45 degrees,
// adds it to page 3, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string stampPath  = "stamp.png";
        const string outputPath = "output.pdf";

        // Verify files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF does not contain a page 3.");
                return;
            }

            // Create an ImageStamp from the image file
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                // Set 50% opacity
                Opacity = 0.5f,
                // Rotate the stamp by 45 degrees
                RotateAngle = 45f
            };

            // Add the stamp to page 3 (Aspose.Pdf uses 1‑based indexing)
            Page page3 = doc.Pages[3];
            page3.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added to page 3 and saved as '{outputPath}'.");
    }
}