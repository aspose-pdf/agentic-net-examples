// Add Foreground Watermark to Last PDF Page
//
// Shows how to load a PDF, create a WatermarkArtifact with styled text, add it as a foreground
// artifact to the document's last page, and save the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // FontRepository, TextState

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the last page (Aspose.Pdf uses 1‑based indexing)
            Page lastPage = doc.Pages[doc.Pages.Count];

            // Create a watermark artifact – style is defined via TextState
            var watermark = new WatermarkArtifact
            {
                Text = "CONFIDENTIAL",
                TextState = new TextState
                {
                    Font = FontRepository.FindFont("Arial"),
                    FontSize = 48,
                    ForegroundColor = Color.FromRgb(0.6, 0.6, 0.6)
                },
                Opacity = 0.3,
                IsBackground = false, // false = foreground
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center
            };

            // Add the watermark to the page's artifact collection
            lastPage.Artifacts.Add(watermark);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
