// Compress PDF Images with Flate Encoding
//
// Demonstrates loading a PDF, configuring ImageCompressionOptions to use Flate encoding, optimizing
// resources, and saving the result.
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
        const string outputPath = "FlateEncodedImages.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Create optimization options
                OptimizationOptions opt = new OptimizationOptions();

                // The ImageCompressionOptions property is read‑only; configure the existing instance
                opt.ImageCompressionOptions.CompressImages = true; // optional but typical
                opt.ImageCompressionOptions.Encoding = ImageEncoding.Flate;
                // You can also adjust quality or other flags if needed, e.g.:
                // opt.ImageCompressionOptions.ImageQuality = 90;

                // Apply the optimization to the document
                doc.OptimizeResources(opt);

                // Save the optimized PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Optimized PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
