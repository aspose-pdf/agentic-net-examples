// Insert Empty Page at Specific Index in PDF
//
// Demonstrates how to insert a blank page at position 10 of an existing PDF using Aspose.Pdf and
// then save the modified document.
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

        // Open the PDF in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert an empty page at position 10 (Aspose.Pdf uses 1‑based indexing)
            // If the document has fewer than 9 pages, the new page will be added at the end.
            doc.Pages.Insert(10);

            // Save the modified document (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Empty page inserted at index 10. Saved to '{outputPath}'.");
    }
}