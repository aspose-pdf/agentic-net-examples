// Insert Empty Page and Copy ArtBox/BleedBox from Another Page
//
// The example loads an existing PDF, adds a new empty page, copies the ArtBox and BleedBox from
// page 4 to the new page, and saves the modified document.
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

        // Load the existing PDF
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 4 exists (pages are 1‑based)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document must contain at least 4 pages.");
                return;
            }

            // Reference page 4 to copy its boxes
            Page sourcePage = doc.Pages[4];

            // Insert a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Copy ArtBox from page 4
            Aspose.Pdf.Rectangle artBox = new Aspose.Pdf.Rectangle(
                sourcePage.ArtBox.LLX,
                sourcePage.ArtBox.LLY,
                sourcePage.ArtBox.URX,
                sourcePage.ArtBox.URY);
            newPage.ArtBox = artBox;

            // Copy BleedBox from page 4
            Aspose.Pdf.Rectangle bleedBox = new Aspose.Pdf.Rectangle(
                sourcePage.BleedBox.LLX,
                sourcePage.BleedBox.LLY,
                sourcePage.BleedBox.URX,
                sourcePage.BleedBox.URY);
            newPage.BleedBox = bleedBox;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}