// Resize PDF Page 16 to A4 Size
//
// Shows how to load a PDF with Aspose.Pdf, verify it has at least 16 pages, change page 16 to A4
// dimensions (595 × 842 points), and save the modified document.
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
        const string outputPath = "Page16A4.pdf";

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
                // Verify the document has at least 16 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 16)
                {
                    Console.Error.WriteLine("The document contains fewer than 16 pages.");
                    return;
                }

                // Retrieve page 16
                Page page16 = doc.Pages[16];

                // Set the page size to A4 dimensions (595 x 842 points)
                page16.PageInfo.Width = 595;
                page16.PageInfo.Height = 842;
                // Optional: reset margins if required
                // page16.PageInfo.Margin = new MarginInfo(0, 0, 0, 0);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Page 16 resized and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
