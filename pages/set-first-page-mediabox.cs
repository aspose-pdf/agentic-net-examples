// Set First Page MediaBox Size
//
// Demonstrates how to load a PDF with Aspose.Pdf, change the MediaBox of the first page to a 300 ×
// 400 point rectangle, and save the modified document.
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
            // Ensure the document has at least one page (pages are 1‑based)
            if (doc.Pages.Count > 0)
            {
                Page firstPage = doc.Pages[1];

                // Create a MediaBox rectangle 300 × 400 points.
                // Lower‑left corner at (0,0), upper‑right at (300,400).
                Aspose.Pdf.Rectangle mediaBox = new Aspose.Pdf.Rectangle(0, 0, 300, 400);

                // Assign the new MediaBox to the first page.
                firstPage.MediaBox = mediaBox;
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}