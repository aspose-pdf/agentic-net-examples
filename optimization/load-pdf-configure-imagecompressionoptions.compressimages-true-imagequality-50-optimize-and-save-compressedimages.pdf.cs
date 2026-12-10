// Load Pdf Configure Imagecompressionoptions.Compressimages True Imagequality 50 Optimize And Save
// Compressedimages.Pdf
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
        const string outputPath = "CompressedImages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create optimization options
            OptimizationOptions optOptions = new OptimizationOptions();

            // Configure the existing ImageCompressionOptions instance (property is read‑only)
            optOptions.ImageCompressionOptions.CompressImages = true;   // enable compression
            optOptions.ImageCompressionOptions.ImageQuality = 50;       // set quality (0‑100)
            // Optional: choose an encoding (e.g., Flate) if desired
            // optOptions.ImageCompressionOptions.Encoding = ImageEncoding.Flate;

            // Apply the optimization to the document
            doc.OptimizeResources(optOptions);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Compressed PDF saved to '{outputPath}'.");
    }
}
