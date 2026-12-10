// Compress PDF Images to Quality 50
//
// Demonstrates loading a PDF, configuring image compression to 50% quality using Aspose.Pdf's
// OptimizationOptions, and saving the optimized document.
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
        const string outputPath = "ImagesCompressed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create optimization options
            var opt = new OptimizationOptions();

            // Configure image compression (the ImageCompressionOptions property is read‑only,
            // so we modify the existing instance instead of assigning a new one)
            opt.ImageCompressionOptions.CompressImages = true;   // enable image compression
            opt.ImageCompressionOptions.ImageQuality = 50;       // JPEG quality (0‑100)
            // Optional: set the encoding if you want explicit JPEG encoding
            // opt.ImageCompressionOptions.Encoding = ImageEncoding.Jpeg;

            // Apply the optimization settings to the document
            doc.OptimizeResources(opt);

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Compressed PDF saved to '{outputPath}'.");
    }
}
