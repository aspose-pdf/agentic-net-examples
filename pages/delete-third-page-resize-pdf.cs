// Delete Third Page and Resize PDF Page
//
// Demonstrates how to open a PDF with Aspose.Pdf, delete the third page, resize the new third page
// to 500 × 800 points, and save the result.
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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there are at least three pages
            if (doc.Pages.Count >= 3)
            {
                // Delete the original third page (1‑based indexing)
                doc.Pages.Delete(3);
            }

            // After deletion, if there is still a third page (originally the fourth),
            // change its size to 500 x 800 points
            if (doc.Pages.Count >= 3)
            {
                Page page = doc.Pages[3]; // 1‑based index
                page.PageInfo.Width  = 500; // points
                page.PageInfo.Height = 800; // points
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}