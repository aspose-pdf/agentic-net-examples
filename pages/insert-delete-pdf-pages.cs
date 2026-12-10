// Insert and Delete PDF Pages with Aspose.Pdf
//
// Demonstrates how to insert a blank page at a specific position, delete another page, and save the
// modified PDF using Aspose.Pdf.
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
            // Aspose.Pdf uses 1‑based page indexing (see page-indexing-one-based rule)

            // Insert an empty page at position 5 (before the current page 5)
            // Use the overload that creates a blank page automatically.
            doc.Pages.Insert(5);

            // Delete page 7 (after insertion)
            doc.Pages.Delete(7);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
