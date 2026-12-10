// Add Rotated Watermark Artifacts to a PDF Page
//
// Demonstrates loading a PDF, creating a WatermarkArtifact, duplicating it with a different
// rotation angle on the same page, and saving the result.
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
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF has no pages.");
                return;
            }

            // Work with the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create the first watermark artifact
            WatermarkArtifact watermark1 = new WatermarkArtifact
            {
                Text = "CONFIDENTIAL",
                // Text styling is defined via TextState
                TextState = new TextState
                {
                    Font = FontRepository.FindFont("Helvetica"),
                    FontSize = 72,
                    ForegroundColor = Color.FromRgb(1.0, 0.0, 0.0) // Red
                },
                Opacity = 0.3,
                Rotation = 45,
                // Center the watermark on the page (optional, but common)
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center
            };

            // Add the first watermark to the page
            page.Artifacts.Add(watermark1);

            // Duplicate the watermark with a different rotation
            WatermarkArtifact watermark2 = new WatermarkArtifact
            {
                Text = watermark1.Text,
                TextState = watermark1.TextState,
                Opacity = watermark1.Opacity,
                Rotation = -45,
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center
            };

            // Add the duplicated watermark to the same page
            page.Artifacts.Add(watermark2);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
