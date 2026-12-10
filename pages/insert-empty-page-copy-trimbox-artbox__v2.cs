// Insert Empty Page and Copy TrimBox/ArtBox from Another Page
//
// Demonstrates how to insert a blank page at a specific position in a PDF, copy the TrimBox and
// ArtBox from an existing page, and save the modified document using Aspose.Pdf.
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
            // Verify that page 15 exists
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document has fewer than 15 pages.");
                return;
            }

            // Insert an empty page at index 7 (1‑based indexing). The overload without a Page argument creates a blank page.
            doc.Pages.Insert(7);

            // References to the new page and the source page (page 15)
            Page newPage = doc.Pages[7];
            Page sourcePage = doc.Pages[15];

            // Copy TrimBox from page 15 to the new page
            newPage.TrimBox = new Rectangle(
                sourcePage.TrimBox.LLX,
                sourcePage.TrimBox.LLY,
                sourcePage.TrimBox.URX,
                sourcePage.TrimBox.URY);

            // Copy ArtBox from page 15 to the new page
            newPage.ArtBox = new Rectangle(
                sourcePage.ArtBox.LLX,
                sourcePage.ArtBox.LLY,
                sourcePage.ArtBox.URX,
                sourcePage.ArtBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
