// Resize and Rotate PDF Page 12
//
// Demonstrates loading a PDF, changing the size of page 12 to 600 × 900 points, rotating it 90°
// clockwise, and saving the result as a new file.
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
        const string outputPath = "ResizeRotate12b.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document contains fewer than 12 pages.");
                return;
            }

            // Access page 12
            Page page12 = doc.Pages[12];

            // Set the page size to 600 x 900 points
            page12.SetPageSize(600, 900);

            // Rotate the page 90 degrees clockwise
            page12.Rotate = Rotation.on90;

            // Save the modified PDF (PDF format, no SaveOptions needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized and rotated page 12 saved to '{outputPath}'.");
    }
}
