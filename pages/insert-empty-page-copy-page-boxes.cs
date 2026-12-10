// Insert Empty Page and Copy Page Boxes from Another Page
//
// Demonstrates how to add a new blank page to a PDF, copy the ArtBox, BleedBox, CropBox, MediaBox,
// and TrimBox from an existing page (page 7), and save the updated document.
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

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source document has at least 7 pages
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document must contain at least 7 pages.");
                return;
            }

            // Reference page 7 (1‑based indexing)
            Page sourcePage = doc.Pages[7];

            // Insert a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Copy the page boxes from page 7 to the new page.
            // Use fully qualified Rectangle to avoid ambiguity.
            newPage.ArtBox   = new Aspose.Pdf.Rectangle(
                                   sourcePage.ArtBox.LLX,
                                   sourcePage.ArtBox.LLY,
                                   sourcePage.ArtBox.URX,
                                   sourcePage.ArtBox.URY);

            newPage.BleedBox = new Aspose.Pdf.Rectangle(
                                   sourcePage.BleedBox.LLX,
                                   sourcePage.BleedBox.LLY,
                                   sourcePage.BleedBox.URX,
                                   sourcePage.BleedBox.URY);

            newPage.CropBox  = new Aspose.Pdf.Rectangle(
                                   sourcePage.CropBox.LLX,
                                   sourcePage.CropBox.LLY,
                                   sourcePage.CropBox.URX,
                                   sourcePage.CropBox.URY);

            newPage.MediaBox = new Aspose.Pdf.Rectangle(
                                   sourcePage.MediaBox.LLX,
                                   sourcePage.MediaBox.LLY,
                                   sourcePage.MediaBox.URX,
                                   sourcePage.MediaBox.URY);

            newPage.TrimBox  = new Aspose.Pdf.Rectangle(
                                   sourcePage.TrimBox.LLX,
                                   sourcePage.TrimBox.LLY,
                                   sourcePage.TrimBox.URX,
                                   sourcePage.TrimBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}