// Resize First PDF Page to A4 Size
//
// Shows how to open a PDF with Aspose.Pdf, set the first page dimensions to A4 (595 × 842 points),
// and save the modified document.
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
        const string outputPath = "FirstPageA4.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document contains at least one page
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF has no pages to resize.");
                return;
            }

            // Aspose.Pdf uses 1‑based page indexing
            Page firstPage = doc.Pages[1];

            // Set the first page size to A4 dimensions (595 x 842 points)
            firstPage.SetPageSize(595, 842);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized PDF saved as '{outputPath}'.");
    }
}