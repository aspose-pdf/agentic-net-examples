// Set MediaBox Size for All PDF Pages
//
// Loads a PDF, changes each page's MediaBox to a 500 × 700 point rectangle, and saves the modified
// document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Fully qualified Rectangle to avoid ambiguity with System.Drawing
                Aspose.Pdf.Rectangle mediaBox = new Aspose.Pdf.Rectangle(0, 0, 500, 700);
                doc.Pages[i].MediaBox = mediaBox;
            }

            // Save the modified document (default PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}