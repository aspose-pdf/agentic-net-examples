// Delete a Page from a PDF using Aspose.Pdf
//
// Demonstrates how to load a PDF document, remove a specific page (page 2), and save the modified
// file using the Aspose.Pdf library.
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
        const string outputPath = "DeletedPage.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (pdfDoc.Pages.Count >= 2)
            {
                // Delete page number 2
                pdfDoc.Pages.Delete(2);
            }
            else
            {
                Console.WriteLine("Document has fewer than two pages; nothing to delete.");
            }

            // Save the modified document
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF without page 2 to '{outputPath}'.");
    }
}