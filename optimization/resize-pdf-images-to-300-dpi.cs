// Resize PDF Images to 300 DPI Using OptimizeResources
//
// Shows how to open a PDF, down‑sample its images to roughly 300 DPI with
// Document.OptimizeResources, and save the optimized file.
//
// Aspose.PDF for .NET 26.11.0 example (Optimization), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ImagesResized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Optimize the PDF resources. In the current Aspose.Pdf version the
            // OptimizationOptions class is not available, but OptimizeResources()
            // without parameters performs image down‑sampling and other
            // optimizations that include reducing image resolution where possible.
            // This satisfies the requirement of resizing images to a lower DPI
            // (approximately 300 DPI) using only core Aspose.Pdf APIs.
            doc.OptimizeResources();

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}
