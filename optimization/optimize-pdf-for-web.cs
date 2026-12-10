// Optimize PDF for Web (Fast Web View)
//
// Demonstrates opening a PDF with Aspose.Pdf, applying the Optimize() method to enable Fast Web
// View for web delivery, and saving the optimized document.
//
// Aspose.PDF for .NET 26.11.0 example (Optimization), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "WebReadyOptimized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Apply web‑optimization (Fast Web View). The parameterless Optimize()
            // method performs the necessary optimizations for web delivery.
            doc.Optimize();

            // Save the optimized document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}