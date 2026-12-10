// Set Custom Size for PDF Page Five
//
// Demonstrates how to load a PDF with Aspose.Pdf, change the dimensions of the fifth page to 600 ×
// 800 points, and save the result as a new file.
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
        const string outputPath = "CustomSize5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least five pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The PDF contains fewer than 5 pages.");
                return;
            }

            // Access page five
            Page page5 = doc.Pages[5];

            // Set custom page size in points (1 point = 1/72 inch)
            page5.PageInfo.Width = 600;
            page5.PageInfo.Height = 800;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Custom sized PDF saved to '{outputPath}'.");
    }
}