// Insert Blank Page at Specific Position in PDF
//
// Demonstrates how to insert a blank page at one‑based position 3 in a PDF document using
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert a blank page at one‑based position 3
            // Pages collection is 1‑based, so index 3 inserts after pages 1 and 2
            doc.Pages.Insert(3);

            // Save the modified document (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Blank page inserted at position 3 and saved to '{outputPath}'.");
    }
}