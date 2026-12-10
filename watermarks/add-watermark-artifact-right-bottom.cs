// Add Right‑Bottom Watermark Artifact to PDF
//
// Loads a PDF, creates a WatermarkArtifact with right‑horizontal and bottom‑vertical alignment,
// adds it to the first page, and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Added for TextState, FontRepository, HorizontalAlignment, VerticalAlignment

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
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Get the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a WatermarkArtifact and set its alignment properties
            WatermarkArtifact watermark = new WatermarkArtifact
            {
                ArtifactHorizontalAlignment = HorizontalAlignment.Right,
                ArtifactVerticalAlignment   = VerticalAlignment.Bottom,
                // Optional: add some visible text so the watermark is noticeable
                Text = "Sample Watermark",
                TextState = new TextState
                {
                    FontSize = 36,
                    Font = FontRepository.FindFont("Arial"),
                    ForegroundColor = Color.Gray
                }
            };

            // Add the artifact to the page's artifact collection
            page.Artifacts.Add(watermark);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
