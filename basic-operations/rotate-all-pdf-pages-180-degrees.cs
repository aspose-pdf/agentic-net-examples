// Rotate All PDF Pages 180 Degrees
//
// Demonstrates opening a PDF with Aspose.Pdf, rotating each page by 180 degrees, and saving the
// result to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Basic operations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // Rotate each page 180 degrees using the correct enum member
                page.Rotate = Rotation.on180;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
    }
}