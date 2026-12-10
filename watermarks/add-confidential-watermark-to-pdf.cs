// Add Confidential Text Watermark to PDF Pages
//
// The example loads an existing PDF, adds a semi‑transparent red "CONFIDENTIAL" watermark to every
// page using WatermarkArtifact, and saves the result.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Add a watermark to each page
            foreach (Page page in doc.Pages)
            {
                var watermark = new WatermarkArtifact
                {
                    Text = "CONFIDENTIAL",
                    TextState = new TextState
                    {
                        FontSize = 72,
                        ForegroundColor = Color.FromRgb(1, 0, 0) // red
                    },
                    Opacity = 0.5, // semi‑transparent
                    ArtifactHorizontalAlignment = HorizontalAlignment.Center,
                    ArtifactVerticalAlignment = VerticalAlignment.Center,
                    Rotation = 45 // optional rotation
                };

                page.Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
