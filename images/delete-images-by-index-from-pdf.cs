// Delete Specific Images from PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, accessing the first page's image resources, deleting
// images by their one‑based resource indexes in descending order to avoid index shifting, and
// saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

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
            // Ensure the document has at least one page (pages are 1‑based)
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The document contains no pages.");
                return;
            }

            Page page = doc.Pages[1]; // first page

            // Delete images with resource indexes 3 and 1.
            // Deleting in descending order prevents index shifting.
            // XImageCollection provides a Delete(int index) method where the index is 1‑based.
            page.Resources.Images.Delete(3);
            page.Resources.Images.Delete(1);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Images removed and PDF saved to '{outputPath}'.");
    }
}