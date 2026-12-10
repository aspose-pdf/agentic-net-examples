// Move Page 12 to Position 4 in a PDF
//
// Demonstrates how to reorder a specific page within a PDF by removing it and inserting it at a new
// 1‑based index using Aspose.Pdf.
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
        const string outputPath = "reordered.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing (page 12 is doc.Pages[12])
            // Retrieve page 12
            Page page12 = doc.Pages[12];

            // Remove the original page 12 from the collection
            doc.Pages.Delete(12);

            // Insert the saved page at the desired position (index 4)
            // Insert also uses 1‑based indexing, so position 4 becomes the fourth page
            doc.Pages.Insert(4, page12);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page reordered and saved to '{outputPath}'.");
    }
}