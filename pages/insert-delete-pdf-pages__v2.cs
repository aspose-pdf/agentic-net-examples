// Insert and Delete PDF Pages with Aspose.Pdf
//
// Shows how to insert an empty page at a specific index, delete another page, and save the updated
// PDF using Aspose.Pdf.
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
            // Aspose.Pdf uses 1‑based page indexing.
            // Insert an empty page at position 8 (becomes the new page 8).
            doc.Pages.Insert(8);

            // Delete page 10 (after the insertion the pages have shifted).
            doc.Pages.Delete(10);

            // Save the modified document as PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
