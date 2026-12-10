// Set Alternative Text for All Images in a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through each page and its images, assigning
// identical alternative text to every image, and saving the updated file.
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
        const string altText    = "Descriptive alternative text for image";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate through each page in the document
            foreach (Page page in doc.Pages)
            {
                // Iterate through each image resource on the current page
                foreach (XImage img in page.Resources.Images)
                {
                    // Assign the same alternative text to every image
                    img.TrySetAlternativeText(altText, page);
                }
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with alt text to '{outputPath}'.");
    }
}