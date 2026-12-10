// Extract First Page of PDF and Save as Separate File
//
// Loads a PDF document, copies its first page into a new PDF document, and saves that page as an
// independent file.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "LayersOutput";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page firstPage = doc.Pages[1];

            // Create a new document that will contain only the first page
            Document singlePageDoc = new Document();
            // Add a copy of the first page to the new document
            singlePageDoc.Pages.Add(firstPage);

            // Save the single‑page document to a file
            string outPath = Path.Combine(outputDir, "first_page.pdf");
            singlePageDoc.Save(outPath);
            Console.WriteLine($"First page saved to '{outPath}'.");
        }
    }
}
