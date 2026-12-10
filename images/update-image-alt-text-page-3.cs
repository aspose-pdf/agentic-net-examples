// Update Image Alt Text on PDF Page 3
//
// Loads a PDF, verifies that page three exists, updates the alternative text of all images on that
// page, and saves the modified document.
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
        const string newAltText = "Description of the updated image";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based; ensure page 3 exists
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Get page three
            Page pageThree = doc.Pages[3];

            // Iterate over all images on page three and set their alternative text
            foreach (XImage img in pageThree.Resources.Images)
            {
                // TrySetAlternativeText returns true on success
                bool success = img.TrySetAlternativeText(newAltText, pageThree);
                if (!success)
                {
                    Console.WriteLine("Failed to set alternative text for an image on page 3.");
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated alt text to '{outputPath}'.");
    }
}