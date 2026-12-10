// Rotate Page 10 and Retrieve Its Dimensions
//
// Loads a PDF, rotates the tenth page by 90 degrees clockwise, then reads the page's width and
// height and writes the values to a text file.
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
        const string outputPath = "Rotated10Size.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 10 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document contains fewer than 10 pages.");
                return;
            }

            // Access page 10
            Page page10 = doc.Pages[10];

            // Rotate page 10 by 90 degrees clockwise using the correct enum
            page10.Rotate = Rotation.on90;

            // Retrieve the page dimensions after rotation
            double width = page10.PageInfo.Width;
            double height = page10.PageInfo.Height;

            // Write dimensions to a text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("Page 10 dimensions after rotation:");
                writer.WriteLine($"Width: {width}");
                writer.WriteLine($"Height: {height}");
            }
        }

        Console.WriteLine($"Dimensions written to '{outputPath}'.");
    }
}
