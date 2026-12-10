// Add Rotated Background Watermark to PDF Pages
//
// Shows how to load a PDF, add a 45-degree semi‑transparent background watermark artifact to each
// page, and save the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a watermark artifact to each page
            foreach (Page page in doc.Pages)
            {
                WatermarkArtifact watermark = new WatermarkArtifact
                {
                    Opacity      = 0.5,   // 50% opacity
                    Rotation     = 45,    // 45-degree rotation
                    IsBackground = true   // render behind page content
                    // Text = "CONFIDENTIAL" // optional watermark text
                };

                page.Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}