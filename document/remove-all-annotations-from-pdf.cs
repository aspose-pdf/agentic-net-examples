// Remove All Annotations from a PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, clear all annotations, and
// save a clean, annotation‑free document.
//
// Aspose.PDF for .NET 26.11.0 example (Document), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "clean_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Remove all annotations from the current page
                doc.Pages[i].Annotations.Clear();
            }

            // Save the cleaned PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotations removed. Clean PDF saved to '{outputPath}'.");
    }
}