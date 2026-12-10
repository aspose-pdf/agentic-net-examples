// Add Text Watermark to PDF Pages
//
// Demonstrates loading a PDF, creating a WatermarkArtifact with a Courier font, applying it to each
// page, and saving the result.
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

        // Load the PDF using the core Document API (no Facades)
        Document doc = new Document(inputPath);

        // Build a watermark artifact – use TextState for font, size and color
        var watermark = new WatermarkArtifact
        {
            Text = "CONFIDENTIAL",
            TextState = new TextState
            {
                Font = FontRepository.FindFont("Courier"),
                FontSize = 72,
                ForegroundColor = Color.FromRgb(0.8, 0.8, 0.8) // light gray
            },
            ArtifactHorizontalAlignment = HorizontalAlignment.Center,
            ArtifactVerticalAlignment = VerticalAlignment.Center,
            Rotation = 45,               // degrees
            Opacity = 0.5f,              // 0 = fully transparent, 1 = opaque
            IsBackground = true         // optional – makes it a background artifact
        };

        // Apply the watermark to every page
        foreach (Page page in doc.Pages)
        {
            page.Artifacts.Add(watermark);
        }

        // Save the watermarked PDF
        doc.Save(outputPath);
        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
