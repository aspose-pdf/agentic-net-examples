// Convert PDF to PPTX with SlidesAsImages and Progress Handler
//
// Shows how to convert a PDF file to PPTX using Aspose.Pdf, rendering each slide as an image and
// attaching a custom progress handler to monitor conversion progress.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "presentation.pdf";
        const string outputPath = "presentation_full.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure PPTX save options
            var pptxOptions = new PptxSaveOptions
            {
                // Render each slide as a raster image instead of preserving vector content
                SlidesAsImages = true,

                // Attach a custom progress handler (UnifiedSaveOptions.CustomProgressHandler)
                CustomProgressHandler = info =>
                {
                    // Show progress for total conversion and per‑page save events
                    switch (info.EventType)
                    {
                        case ProgressEventType.TotalProgress:
                            Console.WriteLine($"Conversion progress: {info.Value}%");
                            break;
                        case ProgressEventType.ResultPageSaved:
                            Console.WriteLine($"Saved page {info.Value} of {info.MaxValue}");
                            break;
                    }
                }
            };

            // Save the document as PPTX using the configured options
            pdfDoc.Save(outputPath, pptxOptions);
        }

        Console.WriteLine($"PDF successfully converted to PPTX: {outputPath}");
    }
}