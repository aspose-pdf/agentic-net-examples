// Add Image Stamp to Page 5 of a PDF
//
// Demonstrates loading a PDF, creating an ImageStamp with specific opacity, quality, and
// alternative text, adding it to the fifth page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampImage = "chart.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 5 pages
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("The document has fewer than 5 pages.");
                    return;
                }

                // Create the ImageStamp and configure its properties
                ImageStamp imgStamp = new ImageStamp(stampImage)
                {
                    Opacity = 0.6,          // 60% opacity
                    Quality = 60,           // JPEG quality (0-100)
                    AlternativeText = "Chart"
                };

                // Add the stamp to page 5 (Aspose.Pdf uses 1‑based indexing)
                Page page5 = doc.Pages[5];
                page5.AddStamp(imgStamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with image stamp to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}