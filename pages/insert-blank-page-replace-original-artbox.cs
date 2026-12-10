// Insert Blank Page and Replace Original Page Using ArtBox
//
// Demonstrates how to insert a blank page at the beginning of a PDF, copy the ArtBox rectangle from
// an existing page, delete the original page, and save the modified document using Aspose.Pdf.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retain a reference to the original page 26 (1‑based indexing)
            Page originalPage = doc.Pages[26];

            // Insert a new blank page at position 1 (Pages.Insert creates a blank page automatically)
            Page newBlankPage = doc.Pages.Insert(1);

            // Copy the ArtBox rectangle from the retained page to the new blank page
            newBlankPage.ArtBox = originalPage.ArtBox;

            // After insertion the original page shifts to page 27. Delete it using its updated Number.
            doc.Pages.Delete(originalPage.Number);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
