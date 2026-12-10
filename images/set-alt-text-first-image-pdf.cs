// Set Alternative Text for the First Image in a PDF
//
// Shows how to load a PDF with Aspose.Pdf, locate the first image on any page, assign alternative
// (alt) text to it, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string newAltText = "Description of the first image";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            bool altSet = false; // track whether the first image has been processed

            // Iterate over all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count && !altSet; i++)
            {
                Page page = doc.Pages[i];

                // Iterate over the image collection; it yields XImage objects directly
                foreach (XImage img in page.Resources.Images)
                {
                    // Set alternative text on the first encountered image
                    img.TrySetAlternativeText(newAltText, page);
                    altSet = true;
                    break; // exit inner foreach after setting the first image
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Alt text set for first image and saved to '{outputPath}'.");
    }
}