// Set ArtBox for All PDF Pages
//
// Loads a PDF, sets the ArtBox rectangle to (0,0,400,600) on every page, and saves the modified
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
            // Iterate pages using 1‑based indexing (Aspose.Pdf)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Set the ArtBox rectangle to (0,0,400,600) for each page
                doc.Pages[i].ArtBox = new Aspose.Pdf.Rectangle(0, 0, 400, 600);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"ArtBox set on all pages and saved to '{outputPath}'.");
    }
}