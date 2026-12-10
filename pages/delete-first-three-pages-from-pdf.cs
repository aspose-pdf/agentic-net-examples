// Delete First Three Pages from PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, deleting pages 1‑3 in descending order to avoid index
// shifting, and saving the modified document.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete pages in descending order to avoid index shifting
            doc.Pages.Delete(3); // Delete original page 3
            doc.Pages.Delete(2); // Delete original page 2
            doc.Pages.Delete(1); // Delete original page 1

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Pages 1-3 removed. Saved to '{outputPath}'.");
    }
}