// Add Semi-Transparent Text Watermark to All PDF Pages
//
// Shows how to load a PDF, create a semi‑transparent text watermark with WatermarkArtifact, apply
// it to every page, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure a semi‑transparent watermark artifact
            var watermark = new WatermarkArtifact
            {
                Text = "CONFIDENTIAL",
                // Font size, colour and optional font are set via TextState
                TextState = new TextState
                {
                    FontSize = 72,
                    ForegroundColor = Color.Gray,
                    // Font is optional; you can specify a font if desired
                    Font = FontRepository.FindFont("Arial")
                },
                Opacity = 0.5,               // 50 % transparency
                Rotation = 45,                // diagonal appearance
                // Center the watermark on each page
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center,
                IsBackground = true           // render behind page content
            };

            // Add the watermark to every page (Aspose.Pdf uses 1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                doc.Pages[i].Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
