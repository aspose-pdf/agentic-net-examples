// Resize and Rotate Page Six of a PDF
//
// Demonstrates opening a PDF, verifying it has at least six pages, setting page six size to 300 ×
// 500 points, rotating it 90° clockwise, and saving the result.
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
        const string outputPath = "SizeRotate6.pdf";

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
                // Verify the document has at least six pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 6)
                {
                    Console.Error.WriteLine("The document contains fewer than 6 pages.");
                    return;
                }

                // Access page six
                Page page = doc.Pages[6];

                // Set the page size to 300 × 500 points
                page.SetPageSize(300, 500);

                // Rotate the page 90 degrees clockwise
                page.Rotate = Rotation.on90;

                // Save the modified PDF (saving without options writes PDF)
                doc.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
