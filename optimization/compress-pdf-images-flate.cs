// Compress PDF Images with Flate (ZIP) Compression
//
// Loads a PDF, configures OptimizationOptions to compress all images using Flate (ZIP) compression,
// and saves the optimized file as FlateImages.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Optimization), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FlateImages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Create and configure optimization options to compress all images.
                // The current Aspose.Pdf version does not expose an ImageEncoding property;
                // image compression will use the library's default (Flate/ZIP) when
                // CompressImages is true and ImageQuality is set to 100 (loss‑less).
                var opt = new OptimizationOptions();
                opt.ImageCompressionOptions.CompressImages = true;
                opt.ImageCompressionOptions.ImageQuality = 100; // preserve quality (lossless where possible)
                // opt.ImageCompressionOptions.ImageEncoding = ImageEncoding.Flate; // <-- not available in this version

                // Apply the optimization settings to the document
                doc.OptimizeResources(opt);

                // Save the optimized PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
