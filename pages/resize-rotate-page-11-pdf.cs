// Resize and Rotate Page 11 of a PDF
//
// The example loads a PDF, changes the size of page 11 to 500 × 700 points, rotates it 90 degrees
// clockwise, and saves the result as a new file.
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
        const string outputPath = "SizeRotate11.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 11 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document does not contain a page 11.");
                return;
            }

            // Access page 11
            Page page = doc.Pages[11];

            // Change page size to 500 x 700 points
            page.PageInfo.Width = 500;
            page.PageInfo.Height = 700;

            // Rotate the page 90 degrees clockwise using the correct API
            page.Rotate = Rotation.on90;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}
