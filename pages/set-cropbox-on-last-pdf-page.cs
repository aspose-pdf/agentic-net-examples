// Set CropBox on Last PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, assign a CropBox rectangle to the last page, and save
// the updated document.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; the last page index is Pages.Count
            int lastPageIndex = doc.Pages.Count;

            // Define the CropBox rectangle (lower‑left X,Y and upper‑right X,Y)
            Aspose.Pdf.Rectangle cropBox = new Aspose.Pdf.Rectangle(100, 100, 500, 700);

            // Assign the CropBox to the last page
            doc.Pages[lastPageIndex].CropBox = cropBox;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}