// Insert Empty Page and Copy CropBox/MediaBox from Another Page
//
// Demonstrates how to insert a new blank page at a specific position in a PDF and assign its
// CropBox and MediaBox from an existing page, then save the document.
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
            // Verify the document has at least 14 pages
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("Document does not contain 14 pages.");
                return;
            }

            // Source page (page 14) from which to copy boxes
            Page sourcePage = doc.Pages[14];

            // Insert a new empty page at index 4 (1‑based indexing)
            Page newPage = doc.Pages.Insert(4);

            // Copy CropBox and MediaBox from page 14
            newPage.CropBox = new Rectangle(
                sourcePage.CropBox.LLX,
                sourcePage.CropBox.LLY,
                sourcePage.CropBox.URX,
                sourcePage.CropBox.URY);

            newPage.MediaBox = new Rectangle(
                sourcePage.MediaBox.LLX,
                sourcePage.MediaBox.LLY,
                sourcePage.MediaBox.URX,
                sourcePage.MediaBox.URY);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
