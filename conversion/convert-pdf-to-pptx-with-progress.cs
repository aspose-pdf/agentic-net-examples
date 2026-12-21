// Convert PDF to PPTX with Progress Reporting
//
// Demonstrates how to convert a PDF file to PPTX using Aspose.Pdf while reporting conversion
// progress via a custom progress handler.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "minutes.pdf";
        const string outputPath = "minutes_progress.pptx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and convert it to PPTX while reporting progress.
        using (Document pdfDoc = new Document(inputPath))
        {
            var pptxOptions = new PptxSaveOptions
            {
                // The CustomProgressHandler receives a ProgressEventHandlerInfo object.
                CustomProgressHandler = info =>
                {
                    // Show progress for the total conversion percentage.
                    if (info.EventType == ProgressEventType.TotalProgress)
                    {
                        Console.WriteLine($"Conversion progress: {info.Value}%");
                    }
                }
            };

            pdfDoc.Save(outputPath, pptxOptions);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}
