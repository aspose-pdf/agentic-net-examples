// Insert Empty Page at Specific Position in PDF
//
// Demonstrates how to insert an empty page at a given 1‑based index in a PDF document using
// Aspose.Pdf and then save the modified file.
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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert an empty page at position 5 (1‑based index)
            // If the document has fewer than 5 pages, the new page is appended at the end.
            doc.Pages.Insert(5);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Inserted empty page at index 5 and saved to '{outputPath}'.");
    }
}