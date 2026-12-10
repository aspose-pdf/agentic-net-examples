// Load A Pdf Add A Centered Blue Courier Watermark Using Watermarkartifact Then Save The Pdf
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a separate WatermarkArtifact instance to each page
            foreach (Page page in doc.Pages)
            {
                var watermark = new WatermarkArtifact
                {
                    Text = "CONFIDENTIAL",
                    TextState = new TextState
                    {
                        Font = FontRepository.FindFont("Courier"),
                        FontSize = 72,
                        ForegroundColor = Color.Blue
                    },
                    ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                    ArtifactVerticalAlignment = VerticalAlignment.Center,
                    Opacity = 0.5,
                    Rotation = 0,
                    IsBackground = false
                };

                page.Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
