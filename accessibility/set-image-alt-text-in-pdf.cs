// Set Image Alternative Text in PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, locating an image resource, assigning alternative
// (alt) text for accessibility, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string newAltText = "Descriptive alternate text for the image";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            bool altSet = false;

            // Iterate through all pages (1‑based indexing) and their image resources
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                foreach (XImage img in page.Resources.Images)
                {
                    // Set alternative text for the first image found
                    img.TrySetAlternativeText(newAltText, page);
                    altSet = true;
                    break; // remove this break if you want to set alt text on all images
                }

                if (altSet) break;
            }

            if (!altSet)
                Console.WriteLine("No images found in the document.");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated image alt text to '{outputPath}'.");
    }
}