// Rotate and Resize Ninth PDF Page
//
// Demonstrates how to open a PDF, rotate the ninth page 90 degrees clockwise, change its dimensions
// to 400 × 600 points, and save the result as a new file.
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
        const string outputPath = "RotatedResized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document does not contain a ninth page.");
                return;
            }

            // Access the ninth page
            Page page = doc.Pages[9];

            // Rotate the page 90 degrees clockwise using the Rotation enum
            page.Rotate = Rotation.on90;

            // Set the page size to 400 x 600 points using SetPageSize
            page.SetPageSize(400, 600);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated and resized PDF to '{outputPath}'.");
    }
}
