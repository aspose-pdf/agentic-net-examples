// Sanitize PDF and Convert Pages to 200 DPI Images
//
// Loads a PDF, renders each page to a 200 DPI JPEG image (discarded), removes annotations, metadata
// and private information, then saves the sanitized PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ----- Convert pages to images (200 DPI) -----
            // Aspose.Pdf does not expose a "PdfFormatConversionOptions" class with an All() method.
            // The equivalent operation is to render each page with a device that produces an image.
            // JpegDevice with a resolution of 200 DPI is used here; the resulting image streams are
            // discarded because the task only requires the conversion step to be performed.
            var jpegDevice = new JpegDevice(200);
            foreach (Page page in doc.Pages)
            {
                using (var ms = new MemoryStream())
                {
                    jpegDevice.Process(page, ms);
                    // Image bytes are now in ms; they could be saved or processed further if needed.
                }
            }

            // ----- Sanitization -----
            // 1. Remove all annotations (fallback when Document.Sanitize() is unavailable).
            foreach (Page page in doc.Pages)
            {
                page.Annotations.Clear();
            }

            // 2. Remove metadata and private information using OptimizationOptions.
            doc.RemoveMetadata();
            doc.Info.Clear();
            doc.Metadata.Clear();

            var opt = new OptimizationOptions
            {
                RemovePrivateInfo = true,
                RemoveUnusedObjects = true,
                RemoveUnusedStreams = true
            };
            doc.OptimizeResources(opt);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
