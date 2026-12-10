// Replace Image Alt Text on PDF Page Four
//
// Demonstrates how to set a new alternative text for all images on the fourth page of a PDF using
// Aspose.Pdf and then save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string newAltText = "New description for the image on page four.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least four pages (1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Document has fewer than 4 pages.");
                return;
            }

            // Get page 4
            Page page = doc.Pages[4];

            // Replace alt text for each image on page 4
            foreach (XImage img in page.Resources.Images)
            {
                // TrySetAlternativeText sets the alt text; returns true on success
                img.TrySetAlternativeText(newAltText, page);
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Alt text updated and saved to '{outputPath}'.");
    }
}