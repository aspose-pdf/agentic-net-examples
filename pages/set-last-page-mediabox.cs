// Set MediaBox of Last PDF Page
//
// Loads a PDF, changes the MediaBox of the last page to a 600 × 800 point rectangle, and saves the
// modified document.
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
            // Aspose.Pdf uses 1‑based page indexing
            int lastPageIndex = doc.Pages.Count;

            // Define a MediaBox rectangle of 600 × 800 points.
            // Lower‑left corner at (0,0), upper‑right at (600,800).
            Aspose.Pdf.Rectangle mediaBox = new Aspose.Pdf.Rectangle(0, 0, 600, 800);

            // Apply the new MediaBox to the last page.
            doc.Pages[lastPageIndex].MediaBox = mediaBox;

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}