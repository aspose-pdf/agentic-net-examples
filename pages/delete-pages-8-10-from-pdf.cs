// Delete Pages 8‑10 from PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, removing pages 8 through 10 by deleting them in
// descending order to avoid index shifting, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Document, PageCollection, etc.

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Page indices are 1‑based. Delete pages 10, 9, and 8 in descending order
            // to avoid index shifting after each deletion.
            for (int pageNum = 10; pageNum >= 8; pageNum--)
            {
                // Ensure the page exists before attempting deletion
                if (pageNum <= doc.Pages.Count)
                {
                    doc.Pages.Delete(pageNum);
                }
            }

            // Save the modified document (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Pages 8‑10 removed. Result saved to '{outputPath}'.");
    }
}