// Clear All Form Fields from a Specific PDF Page
//
// Demonstrates loading a PDF, checking for at least four pages, clearing all form fields on page
// four, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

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
            // Ensure the document has at least 4 pages (1‑based indexing)
            if (doc.Pages.Count >= 4)
            {
                // Access the Forms collection of page 4 and clear all form fields
                doc.Pages[4].Resources.Forms.Clear();
            }
            else
            {
                Console.Error.WriteLine("Document has fewer than 4 pages; no forms cleared.");
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}