// Add WatermarkArtifact to PDF Pages and Report Properties
//
// Loads a PDF, adds a WatermarkArtifact to each page, saves the modified document, and then
// iterates through the pages to output a report of all watermark properties.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                     // Core PDF classes
using Aspose.Pdf.Drawing;            // For Color (cross‑platform)
using Aspose.Pdf.Annotations;        // Not required for WatermarkArtifact but kept for completeness
using Aspose.Pdf.Text;                // For TextState

class WatermarkReport
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the same watermark to every page
            for (int i = 1; i <= doc.Pages.Count; i++)               // 1‑based indexing
            {
                Page page = doc.Pages[i];

                // Create a WatermarkArtifact and set its properties
                WatermarkArtifact watermark = new WatermarkArtifact
                {
                    Text        = "CONFIDENTIAL",
                    Opacity     = 0.3,                                   // 30 % transparent
                    Rotation    = 45,                                    // degrees
                    IsBackground = false,                                 // draw over page content
                    TextState   = new TextState
                    {
                        // Use TextState.ForegroundColor instead of a non‑existent Color property
                        ForegroundColor = Aspose.Pdf.Color.FromRgb(1, 0, 0) // Red (RGB values are 0‑1)
                    }
                };

                // Attach the watermark to the page
                page.Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);

            // Generate a report of all watermarks present in the document
            Console.WriteLine("Watermark Report:");
            Console.WriteLine("-----------------");

            for (int i = 1; i <= doc.Pages.Count; i++)               // 1‑based indexing
            {
                Page page = doc.Pages[i];
                bool pageHasWatermark = false;

                foreach (Artifact artifact in page.Artifacts)
                {
                    if (artifact is WatermarkArtifact wa)
                    {
                        pageHasWatermark = true;
                        Console.WriteLine($"Page {i}:");
                        Console.WriteLine($"  Text        : {wa.Text}");
                        Console.WriteLine($"  Opacity     : {wa.Opacity}");
                        // Retrieve color from TextState.ForegroundColor
                        Console.WriteLine($"  Color (RGB) : {wa.TextState?.ForegroundColor}");
                        Console.WriteLine($"  Rotation    : {wa.Rotation}");
                        Console.WriteLine($"  IsBackground: {wa.IsBackground}");
                        Console.WriteLine();
                    }
                }

                if (!pageHasWatermark)
                {
                    Console.WriteLine($"Page {i}: No watermark artifact found.");
                }
            }
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
