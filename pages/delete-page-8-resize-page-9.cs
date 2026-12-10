// Delete Page 8 and Resize Page 9 in PDF
//
// Shows how to load a PDF with Aspose.Pdf, delete a specific page, change the dimensions of another
// page, and save the modified document.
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
        const string outputPath = "DeleteResize9.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            // Delete page 8
            if (doc.Pages.Count >= 8)
                doc.Pages.Delete(8);
            else
                Console.WriteLine("Document has fewer than 8 pages; nothing to delete.");

            // Resize page 9 (after deletion) to 550 x 750 points
            if (doc.Pages.Count >= 9)
            {
                Page page9 = doc.Pages[9];
                page9.PageInfo.Width  = 550;
                page9.PageInfo.Height = 750;
            }
            else
                Console.WriteLine("Document has fewer than 9 pages after deletion; cannot resize page 9.");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved as '{outputPath}'.");
    }
}