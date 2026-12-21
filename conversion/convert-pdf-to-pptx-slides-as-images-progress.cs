// Convert PDF to PPTX with Slides as Images and Progress Handler
//
// Demonstrates converting a PDF file to PPTX with each slide rendered as an image and tracking
// conversion progress via a custom progress handler.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "proposal.pdf";
        const string outputPath = "proposal_full.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure PPTX save options with SlidesAsImages enabled
            var pptxOptions = new PptxSaveOptions
            {
                SlidesAsImages = true
            };

            // Attach a custom progress handler (UnifiedSaveOptions.CustomProgressHandler)
            pptxOptions.CustomProgressHandler = info =>
            {
                // Log progress information to the console
                Console.WriteLine($"{DateTime.Now:T} - {info.EventType}: {info.Value}% (max {info.MaxValue})");
            };

            // Save the PDF as PPTX using the configured options
            pdfDoc.Save(outputPath, pptxOptions);
        }

        Console.WriteLine($"Conversion completed. Output saved to '{outputPath}'.");
    }
}
