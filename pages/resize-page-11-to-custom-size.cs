// Resize Page 11 to Custom Size
//
// Demonstrates loading a PDF with Aspose.Pdf, changing the size of page 11 to 300 × 500 points, and
// saving the result as a new file.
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
        const string outputPath = "SmallPage.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 11 is accessed with index 11
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document has fewer than 11 pages.");
                return;
            }

            // Set the size of page 11 to 300 × 500 points
            Page pageEleven = doc.Pages[11];
            pageEleven.SetPageSize(300, 500);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}