// Reorder PDF Page 5 to First Position
//
// Demonstrates how to move page 5 of a PDF to the first position using Aspose.Pdf, then saves the
// modified document.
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
            // Aspose.Pdf uses 1‑based page indexing (pages[1] is the first page)
            // Ensure the document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document does not contain 5 pages.");
                return;
            }

            // Extract page 5
            Page page5 = doc.Pages[5];

            // Remove the original page 5
            doc.Pages.Delete(5);

            // Insert the extracted page at position 1 (making it the new first page)
            doc.Pages.Insert(1, page5);

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page reordered and saved to '{outputPath}'.");
    }
}