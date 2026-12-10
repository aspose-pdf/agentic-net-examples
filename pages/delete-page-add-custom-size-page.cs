// Delete a Page and Add a Custom‑Size Page to PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, removing a specific page, adding a new blank page,
// setting its dimensions, and saving the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete page 10 (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count >= 10)
                doc.Pages.Delete(10);
            else
                Console.WriteLine("Document has fewer than 10 pages; delete operation skipped.");

            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Set the size of the new page to 300 x 400 points
            newPage.PageInfo.Width  = 300;
            newPage.PageInfo.Height = 400;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF processed and saved to '{outputPath}'.");
    }
}