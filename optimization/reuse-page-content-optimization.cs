// Reuse Page Content Streams in PDF Optimization
//
// Demonstrates how to open a PDF, enable reuse of page content streams via OptimizationOptions, run
// OptimizeResources, and save the optimized document.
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
        const string outputPath = "ReusedPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure optimization to allow reuse of page content streams
                var opt = new OptimizationOptions
                {
                    AllowReusePageContent = true
                };

                // Apply the optimization with the specified options
                doc.OptimizeResources(opt);

                // Save the optimized document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
