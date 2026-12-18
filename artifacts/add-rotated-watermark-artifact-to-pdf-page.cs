// Add Rotated Watermark Artifact to PDF Page
//
// Shows how to load a PDF, create a WatermarkArtifact with a specific rotation angle, add it to the
// third page, and save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "watermarked.pdf";
        const double rotationAngle = 45.0; // rotation in degrees

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least three pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF contains fewer than three pages.");
                return;
            }

            // Access the third page
            Page page = doc.Pages[3];

            // Create a watermark artifact and set its rotation
            WatermarkArtifact watermark = new WatermarkArtifact
            {
                Text = "Sample Watermark",
                Rotation = rotationAngle
            };

            // Add the watermark to the page's artifacts collection
            page.Artifacts.Add(watermark);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermark added to page 3 and saved as '{outputPath}'.");
    }
}