// Add Blank Page and Delete First Page in PDF
//
// Demonstrates how to load a PDF, append a blank page, remove the original first page, and save the
// result using Aspose.Pdf.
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
        const string outputPath = "AddThenDelete.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a blank page at the end of the document
            doc.Pages.Add();

            // Delete the first page (pages are 1‑based)
            doc.Pages.Delete(1);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}