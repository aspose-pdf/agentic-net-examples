// Delete a PDF Page and Resize Another
//
// Demonstrates loading a PDF, removing page 9, changing the size of page 10, and saving the result
// as a new file.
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
        const string outputPath = "DeleteResize.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 10 pages before any operation
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The PDF must contain at least 10 pages.");
                return;
            }

            // Delete page 9 (Aspose.Pdf uses 1‑based indexing)
            doc.Pages.Delete(9);

            // After deletion, page numbers shift.
            // Change the size of the (new) page 10, if it exists.
            if (doc.Pages.Count >= 10)
            {
                Page pageTen = doc.Pages[10];
                // Example: set size to A4 (595 x 842 points)
                pageTen.SetPageSize(595, 842);
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}