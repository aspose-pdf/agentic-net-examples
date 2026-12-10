// Set BleedBox to CropBox for All PDF Pages
//
// Loads a PDF, copies each page's CropBox to its BleedBox, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for Rectangle if needed (optional)

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Set BleedBox to be identical to CropBox
                // Both properties are of type Aspose.Pdf.Rectangle
                page.BleedBox = page.CropBox;
            }

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"BleedBox set to CropBox for all pages. Saved to '{outputPath}'.");
    }
}