// Add WatermarkArtifact to Multiple PDF Pages
//
// Loads a PDF, creates a WatermarkArtifact with text, adds it to the first page, copies its
// properties to a new instance for the second page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TextState, FontRepository, Color

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
                doc.Pages.Add(); // adds a blank page as the second page

            // Create a watermark artifact with the correct API members
            var watermark = new WatermarkArtifact
            {
                Text = "CONFIDENTIAL",
                TextState = new TextState
                {
                    FontSize = 72,
                    ForegroundColor = Color.Gray,
                    Font = FontRepository.FindFont("Arial")
                },
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center,
                Rotation = 45,
                Opacity = 0.5 // Transparency is expressed via Opacity (0‑1)
            };

            // Add the watermark to the first page (page index is 1‑based)
            doc.Pages[1].Artifacts.Add(watermark);

            // Manually copy the watermark properties to a new instance for the second page
            var watermarkCopy = new WatermarkArtifact
            {
                Text = watermark.Text,
                TextState = new TextState
                {
                    FontSize = watermark.TextState.FontSize,
                    ForegroundColor = watermark.TextState.ForegroundColor,
                    Font = watermark.TextState.Font
                },
                ArtifactHorizontalAlignment = watermark.ArtifactHorizontalAlignment,
                ArtifactVerticalAlignment = watermark.ArtifactVerticalAlignment,
                Rotation = watermark.Rotation,
                Opacity = watermark.Opacity,
                IsBackground = watermark.IsBackground,
                Position = watermark.Position
            };
            doc.Pages[2].Artifacts.Add(watermarkCopy);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
