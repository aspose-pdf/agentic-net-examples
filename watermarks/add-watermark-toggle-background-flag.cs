// Add WatermarkArtifact and Toggle Background Flag
//
// Demonstrates loading a PDF, adding a WatermarkArtifact to each page, toggling its IsBackground
// property after insertion, and saving the modified document.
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
        const string outputPath = "output_watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Apply the watermark to each page
            foreach (Page page in doc.Pages)
            {
                var watermark = new WatermarkArtifact
                {
                    Text = "CONFIDENTIAL",
                    TextState = new TextState
                    {
                        Font = FontRepository.FindFont("Arial"),
                        FontSize = 72,
                        ForegroundColor = Color.FromRgb(1, 0, 0) // Red
                    },
                    Opacity = 0.3,
                    IsBackground = false // initially foreground
                };

                // Add the watermark to the page's artifact collection
                page.Artifacts.Add(watermark);

                // Toggle the IsBackground flag after the artifact has been added
                watermark.IsBackground = !watermark.IsBackground;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
