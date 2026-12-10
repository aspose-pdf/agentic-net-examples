// Resize and Rotate PDF Page 12
//
// Demonstrates opening a PDF, verifying it has at least twelve pages, changing the size of page 12
// to 500 × 700 points, rotating it 90° clockwise, and saving the result.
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
        const string outputPath = "ResizeRotate12.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 12 pages (pages are 1‑based)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document contains fewer than 12 pages.");
                return;
            }

            // Access page 12
            Page page12 = doc.Pages[12];

            // Set new page size: 500 points width, 700 points height
            page12.SetPageSize(500, 700);

            // Rotate the page 90 degrees clockwise using the Rotation enum
            page12.Rotate = Rotation.on90;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized and rotated page 12 saved to '{outputPath}'.");
    }
}
