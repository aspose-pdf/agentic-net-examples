// Reuse Page Content Streams with PDF Optimization
//
// Demonstrates how to enable reuse of page content streams in a PDF by setting
// OptimizationOptions.AllowReusePageContent and applying OptimizeResources, then saving the
// optimized file.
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
        const string outputPath = "ReusedContent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure optimization to allow reuse of page content streams
            OptimizationOptions opt = new OptimizationOptions
            {
                AllowReusePageContent = true
            };

            // Apply the optimization to the document
            doc.OptimizeResources(opt);

            // Save the optimized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}