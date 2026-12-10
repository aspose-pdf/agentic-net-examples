// Compress PDF Images to Quality 60
//
// Loads a PDF, configures image compression to 60% quality using Aspose.Pdf optimization options,
// removes unused objects, and saves the compressed document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_compressed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Configure optimization to compress images with quality 60%
            OptimizationOptions opt = OptimizationOptions.All();
            opt.CompressImages = true;
            opt.ImageQuality = 60; // 0‑100, where 100 is best quality
            // Optional: clean up unused objects/streams
            opt.RemoveUnusedObjects = true;
            opt.RemoveUnusedStreams = true;

            // Apply the optimization to the document
            doc.OptimizeResources(opt);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Compressed PDF saved to '{outputPath}'.");
    }
}
