// Insert Empty Page and Copy TrimBox/ArtBox from Existing Page
//
// The example loads a PDF, adds a new blank page, copies the TrimBox and ArtBox values from page 6
// to the new page, and saves the modified document.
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

        // Load the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 6 exists
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document contains fewer than 6 pages.");
                return;
            }

            // Reference page 6 to copy its box values
            Page sourcePage = doc.Pages[6];

            // Create a new empty page via the Pages collection (Page has no public ctor)
            Page newPage = doc.Pages.Add();

            // Copy TrimBox from page 6
            newPage.TrimBox = new Rectangle(
                sourcePage.TrimBox.LLX,
                sourcePage.TrimBox.LLY,
                sourcePage.TrimBox.URX,
                sourcePage.TrimBox.URY);

            // Copy ArtBox from page 6
            newPage.ArtBox = new Rectangle(
                sourcePage.ArtBox.LLX,
                sourcePage.ArtBox.LLY,
                sourcePage.ArtBox.URX,
                sourcePage.ArtBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
