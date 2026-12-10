// Move PDF Page to First Position
//
// Shows how to copy page 10 before page 1, delete the original page, and save the PDF using
// Aspose.Pdf.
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
            // Aspose.Pdf uses 1‑based page indexing.
            // Insert a copy of page 10 before page 1.
            // The Insert method inserts the page object at the specified position.
            // After insertion the original page 10 shifts to position 11.
            doc.Pages.Insert(1, doc.Pages[10]);

            // Delete the original page (now at position 11).
            doc.Pages.Delete(11);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page moved and saved to '{outputPath}'.");
    }
}