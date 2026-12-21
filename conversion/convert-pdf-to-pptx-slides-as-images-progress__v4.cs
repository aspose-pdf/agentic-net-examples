// Convert PDF to PPTX with Slides as Images and Progress Reporting
//
// Demonstrates converting a PDF file to a PPTX presentation with each slide rendered as an image
// and reporting conversion progress via a custom progress handler.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "contract.pdf";
        const string outputPath = "contract_full.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Configure PPTX save options.
            var pptxOptions = new PptxSaveOptions
            {
                SlidesAsImages = true // Render each slide as an image.
            };

            // Attach a custom progress handler.
            pptxOptions.CustomProgressHandler = info =>
            {
                // Report total conversion progress.
                if (info.EventType == ProgressEventType.TotalProgress)
                {
                    Console.WriteLine($"Conversion progress: {info.Value}%");
                }
            };

            // Save the document as PPTX using the configured options.
            doc.Save(outputPath, pptxOptions);
        }

        Console.WriteLine($"PDF successfully converted to PPTX: {outputPath}");
    }
}
