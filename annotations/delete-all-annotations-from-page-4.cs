// Delete All Annotations from a PDF Page
//
// Demonstrates how to remove every annotation on a specific page (page 4) of a PDF document using
// Aspose.Pdf and then save the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least four pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // Access page 4
            Page pageFour = doc.Pages[4];

            // Delete all annotations on page four
            pageFour.Annotations.Delete();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"All annotations on page 4 have been removed. Saved to '{outputPath}'.");
    }
}