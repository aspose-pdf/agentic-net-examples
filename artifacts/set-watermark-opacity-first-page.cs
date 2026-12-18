// Set Watermark Opacity on First PDF Page
//
// Loads a PDF, iterates over WatermarkArtifact objects on the first page, sets their opacity to
// 50%, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // WatermarkArtifact resides in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page pageOne = doc.Pages[1];

            // Iterate over all artifacts on the first page
            foreach (Artifact artifact in pageOne.Artifacts)
            {
                // Identify WatermarkArtifact instances and set their opacity
                if (artifact is WatermarkArtifact watermark)
                {
                    watermark.Opacity = 0.5f; // 50% opacity
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermark opacity updated and saved to '{outputPath}'.");
    }
}