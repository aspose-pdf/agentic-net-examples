// Resize and Rotate Page 10 of a PDF
//
// Demonstrates how to open a PDF with Aspose.Pdf, change the size of page 10 to 400 × 600 points,
// rotate it 90 degrees clockwise, and save the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "SizeRotate10.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least ten pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document contains fewer than 10 pages.");
                return;
            }

            // Access page 10
            Page page10 = doc.Pages[10];

            // Set the page size to 400 × 600 points
            page10.PageInfo.Width  = 400;
            page10.PageInfo.Height = 600;

            // Rotate the page clockwise (valid values: Rotation.None, Rotation.on90, Rotation.on180, Rotation.on270)
            page10.Rotate = Rotation.on90;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}
