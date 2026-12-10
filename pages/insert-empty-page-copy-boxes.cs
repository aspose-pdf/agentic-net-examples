// Insert Empty Page and Copy Page Boxes
//
// Demonstrates how to insert a blank page into a PDF, copy the ArtBox, BleedBox, CropBox, MediaBox,
// and TrimBox from an existing page, and save the modified document using Aspose.Pdf.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 8 pages
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("Document must contain at least 8 pages.");
                return;
            }

            // Reference page 8 (1‑based indexing)
            Page sourcePage = doc.Pages[8];

            // Insert a new empty page at position 9 (1‑based index). The Insert overload without a Page argument creates a blank page.
            Page newPage = doc.Pages.Insert(9);

            // Copy the page boxes from page 8 to the new page
            newPage.ArtBox   = sourcePage.ArtBox;
            newPage.BleedBox = sourcePage.BleedBox;
            newPage.CropBox  = sourcePage.CropBox;
            newPage.MediaBox = sourcePage.MediaBox;
            newPage.TrimBox  = sourcePage.TrimBox;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with inserted page: {outputPath}");
    }
}