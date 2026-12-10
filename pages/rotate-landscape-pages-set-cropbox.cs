// Rotate Landscape Pages and Set CropBox
//
// Loads a PDF, rotates any page whose width exceeds its height by 90 degrees, applies a CropBox of
// 0,0,300,500 to each page, and saves the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Rotate pages where width > height by 90 degrees
                if (page.PageInfo.Width > page.PageInfo.Height)
                {
                    page.Rotate = Rotation.on90; // correct property and enum
                }

                // Set the CropBox to the required rectangle
                page.CropBox = new Rectangle(0, 0, 300, 500);
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
