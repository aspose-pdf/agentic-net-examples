// Resize Page Nine to 720x1280 Points
//
// Loads a PDF, changes the dimensions of page 9 to 720 × 1280 points (portrait orientation), and
// saves the modified document as LargePortrait.pdf.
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
        const string outputPath = "LargePortrait.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int targetPageNumber = 9;

            if (doc.Pages.Count < targetPageNumber)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; page {targetPageNumber} does not exist.");
                return;
            }

            // Retrieve page 9
            Page page = doc.Pages[targetPageNumber];

            // Set new page size: width = 720 points, height = 1280 points
            // Use the mutable properties of PageInfo instead of a non‑existent constructor
            page.PageInfo.Width = 720;
            page.PageInfo.Height = 1280;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}
