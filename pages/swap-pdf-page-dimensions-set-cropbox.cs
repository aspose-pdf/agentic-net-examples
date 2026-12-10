// Swap PDF Page Dimensions and Set CropBox
//
// Loads a PDF, swaps the width and height of each page by modifying the MediaBox, sets a fixed
// CropBox (0,0,400,600) for every page, and saves the updated document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Current MediaBox dimensions (use correct property names: URX, URY, LLX, LLY)
                double origWidth  = page.MediaBox.URX - page.MediaBox.LLX;
                double origHeight = page.MediaBox.URY - page.MediaBox.LLY;

                // Swap width and height by creating a new MediaBox rectangle
                // Origin is set to (0,0) for simplicity
                page.MediaBox = new Rectangle(0, 0, origHeight, origWidth);

                // Set CropBox to the required rectangle (0,0,400,600)
                page.CropBox = new Rectangle(0, 0, 400, 600);
            }

            // Save the modified PDF (no SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
