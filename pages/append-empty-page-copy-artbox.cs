// Append Empty Page and Copy ArtBox from Existing Page
//
// Demonstrates how to add a new blank page to a PDF, copy the ArtBox rectangle from page 9, and
// save the modified document using Aspose.Pdf.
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

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source document has at least 9 pages (1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document contains fewer than 9 pages.");
                return;
            }

            // Append a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Retrieve the ArtBox rectangle from page 9
            Page sourcePage = doc.Pages[9];
            Aspose.Pdf.Rectangle sourceArtBox = sourcePage.ArtBox;

            // Assign the ArtBox of the new page to match page 9
            newPage.ArtBox = new Aspose.Pdf.Rectangle(
                sourceArtBox.LLX,
                sourceArtBox.LLY,
                sourceArtBox.URX,
                sourceArtBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}