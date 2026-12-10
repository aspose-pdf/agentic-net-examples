// Rotate Specific PDF Pages
//
// Loads a PDF, rotates pages 2 through 4 by 90 degrees clockwise, and saves the modified document
// as RangeRotated.pdf.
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
        const string outputPath = "RangeRotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Rotate pages 2 through 4 (if they exist) by 90 degrees clockwise
            int startPage = 2;
            int endPage = 4;
            int lastPageToRotate = Math.Min(endPage, doc.Pages.Count);

            for (int i = startPage; i <= lastPageToRotate; i++)
            {
                // Aspose.Pdf uses 1‑based page indexing
                // Use the Rotation enum (Rotation.on90) instead of the removed RotationAngle enum
                doc.Pages[i].Rotate = Rotation.on90;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated PDF to '{outputPath}'.");
    }
}
