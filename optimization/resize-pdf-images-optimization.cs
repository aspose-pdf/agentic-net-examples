// Resize PDF Images Using Optimization Options
//
// Demonstrates how to open a PDF, enable image resizing with a maximum resolution of 300 DPI,
// optimize the document resources, and save the result.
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
        const string outputPath = "ResizedImages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create optimization options
            OptimizationOptions optOptions = new OptimizationOptions();

            // Configure image compression options via the existing instance (property is read‑only)
            optOptions.ImageCompressionOptions.ResizeImages = true;
            optOptions.ImageCompressionOptions.MaxResolution = 300;

            // Optimize the document resources according to the specified options
            doc.OptimizeResources(optOptions);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}
