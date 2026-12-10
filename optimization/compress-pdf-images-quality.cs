// Compress PDF Images with Specified Quality
//
// Demonstrates how to open a PDF, enable image compression, set the image quality to 50%, optimize
// the document resources, and save the compressed file.
//
// Aspose.PDF for .NET 26.11.0 example (Optimization), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Optimization; // Added namespace for OptimizationOptions

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "QualityCompressed.pdf";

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

            // Enable image compression and set desired quality
            opt.ImageCompressionOptions.CompressImages = true;
            opt.ImageCompressionOptions.ImageQuality   = 50;

            // Apply the optimization to the document
            doc.OptimizeResources(opt);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Compressed PDF saved to '{outputPath}'.");
    }
}
