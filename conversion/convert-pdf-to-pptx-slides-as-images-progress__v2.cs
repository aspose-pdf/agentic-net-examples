// Convert PDF to PPTX with Slides as Images and Custom Progress Handler
//
// Demonstrates converting a PDF file to a PPTX presentation while rendering each slide as an image
// and reporting conversion progress through a custom progress handler.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "agenda.pdf";
        const string outputPath = "agenda_full.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document within a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure PPTX save options: render slides as images and attach a custom progress handler
            var pptxOptions = new PptxSaveOptions
            {
                SlidesAsImages = true
            };

            // Attach a custom progress handler using the UnifiedSaveOptions.CustomProgressHandler delegate
            pptxOptions.CustomProgressHandler = info =>
            {
                switch (info.EventType)
                {
                    case ProgressEventType.TotalProgress:
                        Console.WriteLine($"Total progress: {info.Value}%");
                        break;
                    case ProgressEventType.SourcePageAnalysed:
                        Console.WriteLine($"Source page analysed: {info.Value}");
                        break;
                    case ProgressEventType.ResultPageCreated:
                        Console.WriteLine($"Result page created: {info.Value}");
                        break;
                    case ProgressEventType.ResultPageSaved:
                        Console.WriteLine($"Result page saved: {info.Value} of {info.MaxValue}");
                        break;
                }
            };

            // Save the PDF as a PPTX file using the configured options
            pdfDoc.Save(outputPath, pptxOptions);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}
