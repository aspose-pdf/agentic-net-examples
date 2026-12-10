// Delete Page and Add Custom Sized Page to PDF
//
// Demonstrates loading a PDF, removing page 15 if it exists, adding a new blank page, setting its
// size to 400 × 500 points, and saving the result.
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
            // Delete page 15 if it exists (Aspose.Pdf uses 1‑based page indexing)
            if (doc.Pages.Count >= 15)
            {
                doc.Pages.Delete(15);
            }
            else
            {
                Console.WriteLine("Document has fewer than 15 pages; deletion skipped.");
            }

            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Set the new page size to 400 x 500 points
            newPage.PageInfo.Width = 400;
            newPage.PageInfo.Height = 500;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}