// Insert Empty Page and Copy ArtBox from Another Page
//
// Shows how to add a blank page to a PDF, copy the ArtBox rectangle from page 2 to the new page,
// and save the modified document using Aspose.Pdf.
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

        // Open the source PDF
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 2 exists
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            // Insert an empty page at the end of the document (1‑based index)
            int newPageIndex = doc.Pages.Count + 1;
            doc.Pages.Insert(newPageIndex); // creates a blank page

            // Retrieve the newly inserted page
            Page newPage = doc.Pages[newPageIndex];

            // Copy the ArtBox from page 2
            Rectangle sourceArtBox = doc.Pages[2].ArtBox;
            newPage.ArtBox = new Rectangle(
                sourceArtBox.LLX,
                sourceArtBox.LLY,
                sourceArtBox.URX,
                sourceArtBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
