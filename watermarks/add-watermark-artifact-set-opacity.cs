// Add Watermark Artifact and Set Opacity
//
// Demonstrates loading a PDF, adding a WatermarkArtifact with text and alignment, changing its
// opacity after insertion, and saving the result.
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

        using (Document doc = new Document(inputPath))
        {
            // Create a WatermarkArtifact instance
            WatermarkArtifact watermark = new WatermarkArtifact();

            // Optional: set watermark text
            watermark.Text = "CONFIDENTIAL";

            // Position the watermark. WatermarkArtifact does not expose a Rect property;
            // instead use Position together with alignment properties.
            watermark.Position = new Point(0, 0);
            watermark.ArtifactHorizontalAlignment = HorizontalAlignment.Center;
            watermark.ArtifactVerticalAlignment = VerticalAlignment.Center;

            // Add the artifact to the first page
            doc.Pages[1].Artifacts.Add(watermark);

            // After addition, modify its opacity to 0.8
            watermark.Opacity = 0.8;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
