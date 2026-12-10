// Insert Blank Page with Copied ArtBox and BleedBox
//
// Loads a PDF, copies the ArtBox and BleedBox from page 13, inserts a new blank page at index 1,
// applies the copied boxes to the new page, and saves the modified document.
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

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 13 pages.
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The document must contain at least 13 pages.");
                return;
            }

            // Capture ArtBox and BleedBox from the original page 13.
            Page sourcePage = doc.Pages[13];
            Aspose.Pdf.Rectangle sourceArtBox = sourcePage.ArtBox;
            Aspose.Pdf.Rectangle sourceBleedBox = sourcePage.BleedBox;

            // Insert a new blank page at index 1 (1‑based).
            Page insertedPage = doc.Pages.Insert(1);

            // Assign the captured boxes to the newly inserted page.
            insertedPage.ArtBox = sourceArtBox;
            insertedPage.BleedBox = sourceBleedBox;

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
