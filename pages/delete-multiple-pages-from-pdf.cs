// Delete Multiple Pages from PDF
//
// Shows how to load a PDF with Aspose.Pdf, delete specific pages in descending order to keep page
// numbering correct, and save the modified document.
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
        const string outputPath = "MultiDeleted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete pages in descending order to keep original numbering valid
            // Aspose.Pdf uses 1‑based indexing (page 5 is the fifth page)
            doc.Pages.Delete(5); // delete original page 5
            doc.Pages.Delete(3); // delete original page 3

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Pages 3 and 5 removed. Saved as '{outputPath}'.");
    }
}