// Replace Image Alt Text on PDF Page Two
//
// Shows how to open a PDF with Aspose.Pdf, access page two, iterate its images, set a longer
// alternative text for accessibility, and save the updated file.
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
        const string newAltText = "This is a detailed description of the image on page two, providing context and meaning for accessibility purposes.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that page two exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than two pages.");
                return;
            }

            Page pageTwo = doc.Pages[2];

            // Iterate over all images on page two and replace their alt text
            foreach (XImage img in pageTwo.Resources.Images)
            {
                // TrySetAlternativeText returns true on success
                bool success = img.TrySetAlternativeText(newAltText, pageTwo);
                if (!success)
                {
                    Console.Error.WriteLine("Failed to set alternative text for an image on page two.");
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with updated alt text to '{outputPath}'.");
    }
}