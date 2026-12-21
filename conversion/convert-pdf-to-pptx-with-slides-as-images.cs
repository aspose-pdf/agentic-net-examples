// Convert PDF to PPTX with Slides as Images and Progress Handler
//
// Demonstrates converting a PDF to PPTX where each slide is rendered as an image and a custom
// progress handler reports conversion progress.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "brochure.pdf";
        const string outputPath = "brochure_full.pptx";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure PPTX save options:
                // - SlidesAsImages = true converts each slide to an image (required)
                // - CustomProgressHandler receives conversion progress events
                var pptxOptions = new PptxSaveOptions
                {
                    SlidesAsImages = true,
                    CustomProgressHandler = info =>
                    {
                        // Report total progress percentage when available
                        if (info.EventType == ProgressEventType.TotalProgress)
                        {
                            Console.WriteLine($"Conversion progress: {info.Value}%");
                        }
                    }
                };

                // Save the document as PPTX using the options
                doc.Save(outputPath, pptxOptions);
            }

            Console.WriteLine($"PDF successfully converted to PPTX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
