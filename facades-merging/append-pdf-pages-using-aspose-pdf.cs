// Append PDF Pages to Another PDF
//
// Demonstrates how to load two PDF documents with Aspose.Pdf, append all pages from a source PDF to
// the end of a destination PDF, and save the merged result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string firstPdfPath  = "first.pdf";   // destination PDF
        const string secondPdfPath = "second.pdf";  // source PDF to append
        const string outputPath    = "merged.pdf"; // result PDF

        // Verify input files exist
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"Error: File not found – {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"Error: File not found – {secondPdfPath}");
            return;
        }

        try
        {
            // Load the destination (first) PDF
            var targetDoc = new Document(firstPdfPath);

            // Load the source (second) PDF whose pages we want to append
            var sourceDoc = new Document(secondPdfPath);

            // Append all pages from sourceDoc to the end of targetDoc using Pages.Insert
            // Insert expects a 1‑based page number where insertion starts and a PageCollection to insert.
            // targetDoc.Pages.Count + 1 points to the position after the last existing page.
            targetDoc.Pages.Insert(targetDoc.Pages.Count + 1, sourceDoc.Pages);

            // Save the merged result
            targetDoc.Save(outputPath);

            Console.WriteLine($"Successfully appended '{secondPdfPath}' to '{firstPdfPath}'. Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
