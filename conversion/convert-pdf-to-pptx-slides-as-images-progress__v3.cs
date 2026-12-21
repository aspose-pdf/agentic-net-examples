// Convert PDF to PPTX with Slides as Images and Progress Handler
//
// Demonstrates converting a PDF file to a PPTX presentation with each slide rendered as an image
// and a custom progress handler to monitor conversion progress.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    // Progress handler matching the delegate expected by PptxSaveOptions.CustomProgressHandler
    private static void ProgressHandler(PptxSaveOptions.ProgressEventHandlerInfo info)
    {
        // The ProgressEventHandlerInfo provides EventType, Value and MaxValue.
        // Report total progress as a percentage, otherwise log the event details.
        if (info.EventType == ProgressEventType.TotalProgress)
        {
            Console.WriteLine($"Conversion progress: {info.Value}%");
        }
        else
        {
            Console.WriteLine($"Event {info.EventType}: {info.Value}/{info.MaxValue}");
        }
    }

    static void Main()
    {
        const string inputPath = "minutes.pdf";
        const string outputPath = "minutes_full.pptx";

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
                SlidesAsImages = true,               // Render each slide as an image
                CustomProgressHandler = ProgressHandler // Attach progress handler
            };

            // Save the PDF as PPTX using the specified options
            pdfDoc.Save(outputPath, pptxOptions);
        }

        Console.WriteLine($"Conversion completed. Output saved to '{outputPath}'.");
    }
}
