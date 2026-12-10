// Resize and Rotate Page 14 of a PDF
//
// The example opens a PDF, changes the size of page 14 to A4 dimensions (595 × 842 points), rotates
// it 90 degrees clockwise, and saves the result as a new file.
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
        const string outputPath = "A4Rotated14.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify the document has at least 14 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 14)
                {
                    Console.Error.WriteLine("The document contains fewer than 14 pages.");
                    return;
                }

                // Access page 14
                Page page = doc.Pages[14];

                // Set the page size to A4 (595 x 842 points)
                page.PageInfo = new PageInfo
                {
                    Width = 595,
                    Height = 842
                };

                // Rotate the page 90 degrees clockwise using the correct API
                page.Rotate = Rotation.on90;

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Successfully saved '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
