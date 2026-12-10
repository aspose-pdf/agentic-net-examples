// Resize and Rotate PDF Page
//
// Demonstrates how to load a PDF, change the size of page 8, rotate it 90 degrees clockwise, and
// save the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ResizeRotate.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The PDF contains fewer than 8 pages.");
                return;
            }

            // Access page 8
            Page page = doc.Pages[8];

            // Change page size (width, height) in points.
            // Example size: 600 x 800 points.
            page.SetPageSize(600, 800);

            // Rotate the page 90 degrees clockwise using the Rotation enum
            page.Rotate = Rotation.on90;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized and rotated PDF saved as '{outputPath}'.");
    }
}
