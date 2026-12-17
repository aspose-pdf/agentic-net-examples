// Set Image Alt Text in PDF for Accessibility
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through each page's image resources,
// assigning descriptive alternative text to improve accessibility, and saving the updated document.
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
        const string altText    = "Descriptive keywords for the image";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate over each page in the document
            foreach (Page page in doc.Pages)
            {
                // Iterate over each image resource on the page
                foreach (XImage img in page.Resources.Images)
                {
                    // Set the alternative text (alt) for the image
                    img.TrySetAlternativeText(altText, page);
                }
            }

            // Save the modified PDF (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated image alt text to '{outputPath}'.");
    }
}