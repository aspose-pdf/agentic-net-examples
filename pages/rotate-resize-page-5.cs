// Rotate and Resize PDF Page 5
//
// Demonstrates loading a PDF with Aspose.Pdf, rotating the fifth page 90° clockwise, resizing it to
// 300 × 500 points, and saving the modified document.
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
        const string outputPath = "RotateResize5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages (pages are 1‑based)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The PDF contains fewer than 5 pages.");
                return;
            }

            // Access page 5
            Page page = doc.Pages[5];

            // Rotate 90 degrees clockwise using the Rotation enum
            page.Rotate = Rotation.on90;

            // Resize page to 300 x 500 points
            page.SetPageSize(300, 500);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated and resized PDF saved as '{outputPath}'.");
    }
}
