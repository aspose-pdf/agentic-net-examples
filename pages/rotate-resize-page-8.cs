// Rotate and Resize Page 8 of a PDF
//
// Demonstrates how to open a PDF, rotate the eighth page 90 degrees clockwise, change its size to
// 550 × 750 points, and save the result as a new file.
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
        const string outputPath = "RotateResize8.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document has fewer than 8 pages.");
                return;
            }

            // Access page 8
            Page page = doc.Pages[8];

            // Rotate the page 90 degrees clockwise using the correct Rotate property
            page.Rotate = Rotation.on90;

            // Resize the page to 550 x 750 points
            page.SetPageSize(550, 750);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated and resized PDF to '{outputPath}'.");
    }
}
