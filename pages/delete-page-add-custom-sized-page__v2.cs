// Delete a Page and Add a Custom‑Sized Page to a PDF
//
// Demonstrates opening a PDF with Aspose.Pdf, removing the second page, adding a new page with a
// specific size (500 × 700 points), and saving the modified document.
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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete page 2 if it exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count >= 2)
                doc.Pages.Delete(2);

            // Add a new page at the end of the document
            Page newPage = doc.Pages.Add();

            // Set the page size to 500 x 700 points
            newPage.PageInfo.Width  = 500;
            newPage.PageInfo.Height = 700;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}