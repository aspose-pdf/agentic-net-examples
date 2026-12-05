using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "CombinedOptimizations.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set up optimization options:
            // - RemoveUnusedObjects: deletes objects that are not referenced
            // - LinkDuplicateStreams: merges identical streams to a single reference
            // Note: The "ReusePageContent" option is not available in the current
            // Aspose.Pdf version, so it is omitted.
            var opt = new OptimizationOptions
            {
                RemoveUnusedObjects = true,
                LinkDuplicateStreams = true
            };

            // Apply the optimizations to the document
            doc.OptimizeResources(opt);

            // Save the optimized PDF; default Save writes PDF format
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}
