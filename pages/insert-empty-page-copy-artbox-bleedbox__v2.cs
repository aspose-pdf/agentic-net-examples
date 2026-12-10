// Insert Empty Page and Copy ArtBox/BleedBox
//
// Loads a PDF, inserts a blank page at index 2, copies the ArtBox and BleedBox from page 31 to the
// new page, and saves the modified document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 31 exists
            if (doc.Pages.Count < 31)
            {
                Console.Error.WriteLine("Document does not contain page 31.");
                return;
            }

            // Retrieve page 31 to copy its ArtBox and BleedBox
            Page sourcePage = doc.Pages[31];

            // Insert a new empty page at index 2 (1‑based indexing)
            // The Insert method without a Page argument creates a blank page and returns it.
            Page newPage = doc.Pages.Insert(2);

            // Copy ArtBox and BleedBox from page 31
            Aspose.Pdf.Rectangle artBox = sourcePage.ArtBox;
            Aspose.Pdf.Rectangle bleedBox = sourcePage.BleedBox;
            newPage.ArtBox = artBox;
            newPage.BleedBox = bleedBox;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
