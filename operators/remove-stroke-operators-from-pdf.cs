// Remove Stroke Operators from PDF Pages
//
// Shows how to access each page's operator collection, delete all Stroke operators, and save the
// resulting cleaned PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all pages (1‑based indexing)
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // OperatorCollection is obtained directly from page.Contents
                OperatorCollection ops = page.Contents;

                // Remove Stroke operators (iterate backwards because Delete shifts indices)
                for (int i = ops.Count; i >= 1; i--)
                {
                    if (ops[i] is Stroke)
                    {
                        ops.Delete(i); // Delete uses 1‑based index
                    }
                }
            }

            // Save the cleaned PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
