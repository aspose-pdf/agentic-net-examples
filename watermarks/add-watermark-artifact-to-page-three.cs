// Add Watermark Artifact to Page 3 of a PDF
//
// Demonstrates loading a PDF, creating a default WatermarkArtifact, adding it to the third page,
// and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least three pages (pages are 1‑based)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document contains fewer than 3 pages.");
                return;
            }

            // Get page 3
            Page page = doc.Pages[3];

            // Create a WatermarkArtifact with default settings (default alignment)
            WatermarkArtifact watermark = new WatermarkArtifact();

            // Add the artifact to the page's artifact collection
            page.Artifacts.Add(watermark);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermark added to page 3 and saved as '{outputPath}'.");
    }
}