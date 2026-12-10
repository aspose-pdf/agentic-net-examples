// Resize Page 5 of PDF to 720×1280 Points
//
// Demonstrates how to load a PDF with Aspose.Pdf, verify it has at least five pages, change the
// size of page five to 720 × 1280 points, and save the result as a new file.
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
        const string outputPath = "Page5Large.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least five pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            // Access page 5
            Page page5 = doc.Pages[5];

            // Change the page size to 720 × 1280 points
            page5.PageInfo.Width = 720;
            page5.PageInfo.Height = 1280;

            // Save the modified PDF (default PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}