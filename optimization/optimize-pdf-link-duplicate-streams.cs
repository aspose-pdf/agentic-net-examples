// Optimize PDF by Linking Duplicate Streams
//
// Demonstrates loading a PDF, enabling the LinkDuplicateStreams option, optimizing resources, and
// saving the resulting file.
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
        const string outputPath = "LinkedDuplicates.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure optimization to link duplicate streams
            OptimizationOptions optOptions = new OptimizationOptions
            {
                LinkDuplicateStreams = true
            };

            // Optimize the document resources according to the options
            doc.OptimizeResources(optOptions);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}