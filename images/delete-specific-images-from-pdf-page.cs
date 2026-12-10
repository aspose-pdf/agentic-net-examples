// Delete Specific Images from a PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, remove selected images from a given page, and save the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 5 exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("The document has fewer than 5 pages.");
                    return;
                }

                Page page = doc.Pages[5];

                // Delete images at indexes 4, 3, and 1 (descending order to avoid index shift)
                int[] indexesToDelete = { 4, 3, 1 };
                foreach (int idx in indexesToDelete)
                {
                    // Ensure the index is within the current image collection range
                    if (idx >= 1 && idx <= page.Resources.Images.Count)
                    {
                        // XImageCollection provides a Delete method (1‑based)
                        page.Resources.Images.Delete(idx);
                    }
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Images removed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}