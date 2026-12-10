// Add Large Blue Watermark to PDF Pages
//
// Demonstrates loading a PDF, creating a WatermarkArtifact with a 72‑point blue font, adding it to
// each page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;   // WatermarkArtifact
using Aspose.Pdf.Text;          // TextState

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all pages (Aspose.Pdf uses 1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Create a new WatermarkArtifact for this page
                var watermark = new WatermarkArtifact
                {
                    // The visual style is defined via TextState, not direct properties
                    TextState = new TextState
                    {
                        FontSize        = 72,
                        ForegroundColor = Color.Blue
                    }
                };

                // Add the artifact to the page's artifact collection
                page.Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
