// Clone PDF and Preserve Watermark Artifacts
//
// Loads a PDF, adds a WatermarkArtifact to each page, clones the document by copying pages
// (preserving the watermarks), and saves the result as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cloned_with_watermark.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the original PDF
        using (Document original = new Document(inputPath))
        {
            // Create a watermark artifact
            var watermark = new WatermarkArtifact
            {
                Text = "CONFIDENTIAL",
                TextState = new TextState
                {
                    FontSize = 72,
                    ForegroundColor = Color.FromRgb(0.8, 0.8, 0.8) // light gray
                },
                Rotation = 45,
                Opacity = 0.3,
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center,
                IsBackground = true
            };

            // Add the watermark to every page (artifacts belong to pages, not the document)
            foreach (Page page in original.Pages)
            {
                page.Artifacts.Add(watermark);
            }

            // Clone the document by copying its pages into a new Document instance.
            // Adding a page from another document creates a deep copy, preserving artifacts.
            using (Document clone = new Document())
            {
                foreach (Page page in original.Pages)
                {
                    clone.Pages.Add(page);
                }

                clone.Save(outputPath);
            }
        }

        Console.WriteLine($"Cloned PDF with watermark saved to '{outputPath}'.");
    }
}
