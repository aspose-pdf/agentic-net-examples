// Delete Annotation at Index 2 from Page 4
//
// Demonstrates loading a PDF, verifying the page count, accessing page 4, checking the annotation
// collection, deleting the annotation at zero‑based index 2, and saving the updated document using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least four pages (Aspose.Pdf uses 1‑based page indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // Get page 4
            Page page = doc.Pages[4];

            // Ensure the annotation collection has an element at index 2 (zero‑based)
            if (page.Annotations.Count > 2)
            {
                // Delete the annotation at index 2
                page.Annotations.Delete(2);
            }
            else
            {
                Console.Error.WriteLine("Annotation index 2 does not exist on page 4.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotation removed and PDF saved to '{outputPath}'.");
    }
}