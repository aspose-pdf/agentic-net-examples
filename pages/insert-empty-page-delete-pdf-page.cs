// Insert Empty Page and Delete a Page in PDF
//
// Demonstrates how to insert a blank page at a specific position, remove another page, and save the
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
            // Insert an empty page at index 2 (Aspose.Pdf uses 1‑based indexing).
            // The Insert method without a Page argument creates a blank page and returns it.
            Page emptyPage = doc.Pages.Insert(2);

            // Delete the page at index 4 (after the insertion).
            if (doc.Pages.Count >= 4)
            {
                doc.Pages.Delete(4);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
