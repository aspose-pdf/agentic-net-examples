// Resize and Rotate Page 8 of a PDF
//
// Shows how to open a PDF with Aspose.Pdf, change the size of a specific page, rotate it, and save
// the modified document.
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

        try
        {
            // Open the PDF inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 8 pages.
                if (doc.Pages.Count < 8)
                {
                    Console.Error.WriteLine("The document has fewer than 8 pages.");
                    return;
                }

                // Access page 8 (Aspose.Pdf uses 1‑based indexing).
                Page page = doc.Pages[8];

                // Set the page size to 500 × 700 points.
                page.SetPageSize(500, 700);

                // Rotate the page 90 degrees clockwise.
                page.Rotate = Rotation.on90;

                // Save the modified PDF.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Page 8 resized and rotated. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
