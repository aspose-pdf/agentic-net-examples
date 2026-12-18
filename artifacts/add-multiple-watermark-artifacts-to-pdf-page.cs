// Add Multiple Watermark Artifacts to a PDF Page
//
// Shows how to load a PDF, create two WatermarkArtifact objects with custom text, opacity, and
// styling, add them to page 5 via the ArtifactCollection, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // TextState, FontRepository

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

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            Page page = doc.Pages[5];

            var watermark1 = new WatermarkArtifact
            {
                Text = "Confidential",
                Opacity = 0.5,
                TextState = new TextState
                {
                    FontSize = 72,
                    ForegroundColor = Color.FromRgb(1, 0, 0), // Red
                    Font = FontRepository.FindFont("Arial")
                },
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center
            };

            var watermark2 = new WatermarkArtifact
            {
                Text = "Draft",
                Opacity = 0.3,
                TextState = new TextState
                {
                    FontSize = 48,
                    ForegroundColor = Color.FromRgb(0, 0, 1), // Blue
                    Font = FontRepository.FindFont("Arial")
                },
                ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                ArtifactVerticalAlignment = VerticalAlignment.Center
            };

            page.Artifacts.Add(watermark1);
            page.Artifacts.Add(watermark2);

            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermark artifacts added to page 5 and saved as '{outputPath}'.");
    }
}
