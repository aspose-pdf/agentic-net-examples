// Remove Unused Streams from PDF
//
// Loads a PDF, configures OptimizationOptions to remove unused streams, applies OptimizeResources,
// and saves the optimized document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "UnusedStreamsRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block to ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure optimization to remove unused streams
            OptimizationOptions opt = new OptimizationOptions
            {
                RemoveUnusedStreams = true
            };

            // Apply the optimization to the document
            doc.OptimizeResources(opt);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}