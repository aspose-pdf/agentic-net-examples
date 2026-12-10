// Insert Empty Page at Specific Position in PDF
//
// Demonstrates how to insert an empty page at a given index (20) in a PDF document using Aspose.Pdf
// and save the result.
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

        // Open the PDF in a using block to ensure proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert an empty page at position 20 (Aspose.Pdf uses 1‑based indexing)
            doc.Pages.Insert(20);

            // Save the modified document; Save() always writes PDF format
            doc.Save(outputPath);
        }

        Console.WriteLine($"Inserted empty page at index 20 and saved to '{outputPath}'.");
    }
}