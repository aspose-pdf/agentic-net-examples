// Delete First Page from PDF
//
// Demonstrates how to load a PDF with Aspose.Pdf, remove its first page, and save the result as a
// new file.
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
        const string outputPath = "TrimmedStart.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based; delete the first page
            doc.Pages.Delete(1);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"First page removed. Saved as '{outputPath}'.");
    }
}