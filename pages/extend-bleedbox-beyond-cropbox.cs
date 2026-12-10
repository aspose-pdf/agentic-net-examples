// Extend BleedBox Beyond CropBox in PDF
//
// Demonstrates how to load a PDF with Aspose.Pdf, read each page's CropBox, create a BleedBox that
// extends 5 points on all sides, assign it to the page, and save the updated document.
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
        const string outputPath = "output_bleed.pdf";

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

                // Get the existing CropBox
                Aspose.Pdf.Rectangle crop = page.CropBox;

                // Create a BleedBox that extends 5 points beyond each side of the CropBox
                Aspose.Pdf.Rectangle bleed = new Aspose.Pdf.Rectangle(
                    crop.LLX - 5,
                    crop.LLY - 5,
                    crop.URX + 5,
                    crop.URY + 5);

                // Assign the new BleedBox to the page
                page.BleedBox = bleed;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"BleedBox set and saved to '{outputPath}'.");
    }
}