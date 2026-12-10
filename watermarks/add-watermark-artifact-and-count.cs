// Add Watermark Artifact and Count PDF Artifacts
//
// The example loads a PDF, adds a WatermarkArtifact to each page, enumerates all page artifacts to
// count them, saves the modified PDF, and writes the count to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // needed for TextState

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output_watermarked.pdf";
        const string countFile = "artifact_count.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        int artifactCount = 0;

        // Document disposal with using (rule: document-disposal-with-using)
        using (Document doc = new Document(inputPdf))
        {
            // Add a watermark artifact to each page (1‑based page indexing per rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // WatermarkArtifact does not expose a Color property – use TextState.ForegroundColor instead
                WatermarkArtifact watermark = new WatermarkArtifact();
                watermark.Text = "CONFIDENTIAL";
                watermark.TextState = new TextState
                {
                    FontSize = 48,
                    // FromRgb expects values in the 0..1 range
                    ForegroundColor = Aspose.Pdf.Color.FromRgb(0.8, 0.0, 0.0)
                };
                watermark.Opacity = 0.3f; // 30 % opacity

                page.Artifacts.Add(watermark);
            }

            // Enumerate artifacts on all pages to count them
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                foreach (Artifact artifact in page.Artifacts)
                {
                    artifactCount++;
                }
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        // Write the artifact count to a text file
        File.WriteAllText(countFile, artifactCount.ToString());

        Console.WriteLine($"Watermark added. Artifact count saved to '{countFile}'.");
    }
}
