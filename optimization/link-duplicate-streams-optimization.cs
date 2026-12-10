// Link Duplicate Streams During PDF Optimization
//
// Demonstrates how to enable linking of duplicate streams in a PDF by setting
// OptimizationOptions.LinkDuplicateStreams and applying OptimizeResources, then saving the
// optimized document.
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
        const string outputPath = "DuplicateStreamsLinked.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create optimization options and enable linking of duplicate streams
            OptimizationOptions opt = new OptimizationOptions
            {
                LinkDuplicateStreams = true
            };

            // Apply the optimization to the document
            doc.OptimizeResources(opt);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}