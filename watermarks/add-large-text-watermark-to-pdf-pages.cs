// Add Large Text Watermark to PDF Pages
//
// Shows how to load a PDF, create a WatermarkArtifact with 72‑point Arial text, apply it to every
// page, and save the watermarked document.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;   // WatermarkArtifact resides here
using Aspose.Pdf.Text;      // TextState and FontRepository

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
            // Create a watermark artifact
            WatermarkArtifact watermark = new WatermarkArtifact();

            // Set the visible text of the watermark
            watermark.Text = "CONFIDENTIAL";

            // Configure the text appearance: FontSize 72 (large) and a common font
            watermark.TextState.FontSize = 72;
            watermark.TextState.Font = FontRepository.FindFont("Arial");

            // Add the watermark to every page in the document
            foreach (Page page in doc.Pages)
            {
                page.Artifacts.Add(watermark);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}