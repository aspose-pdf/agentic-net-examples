// Set FloatingBox Top Position in PDF
//
// Loads a PDF, iterates through its pages to find FloatingBox objects, updates their Top
// coordinate, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const double newTop    = 500.0; // desired top coordinate (points)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Paragraphs collection may contain FloatingBox objects
                foreach (var paragraph in page.Paragraphs)
                {
                    if (paragraph is FloatingBox fb)
                    {
                        // Set the Top coordinate of the absolutely positioned FloatingBox
                        fb.Top = newTop;
                    }
                }
            }

            // Save the modified PDF (no SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated FloatingBox top coordinate to '{outputPath}'.");
    }
}