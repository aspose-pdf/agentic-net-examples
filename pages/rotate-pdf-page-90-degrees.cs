// Rotate PDF Page by 90 Degrees
//
// Loads a PDF, rotates the fourth page 90 degrees clockwise using Aspose.Pdf, and saves the
// modified document as RotatedPage.pdf.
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
        const string outputPath = "RotatedPage.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 4 is at index 4
            if (doc.Pages.Count >= 4)
            {
                // Rotate the page by 90 degrees clockwise using the Rotate property
                doc.Pages[4].Rotate = Rotation.on90;
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated page saved to '{outputPath}'.");
    }
}
