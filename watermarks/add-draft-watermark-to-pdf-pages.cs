// Add Draft Watermark to All PDF Pages
//
// Loads a PDF, adds a semi‑transparent "DRAFT" watermark to each page using WatermarkArtifact, and
// saves the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Create a watermark artifact with custom text
                WatermarkArtifact watermark = new WatermarkArtifact
                {
                    Text    = "DRAFT",
                    Opacity = 0.5,                     // 50 % opacity
                    // Optional: set the color of the watermark text
                    // Color = Aspose.Pdf.Color.FromRgb(0.8, 0.0, 0.0) // light red
                };

                // Add the watermark to the current page's artifact collection
                doc.Pages[i].Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}