// Resize Second PDF Page to A4 Size
//
// Shows how to open a PDF with Aspose.Pdf, change the dimensions of the second page to A4 (595 ×
// 842 points), and save the modified document.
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
        const string outputPath = "SecondPageA4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF contains fewer than 2 pages.");
                return;
            }

            // Access the second page (index 2)
            Page secondPage = doc.Pages[2];

            // Set page size to A4 dimensions in points (595 x 842)
            secondPage.SetPageSize(595, 842);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}