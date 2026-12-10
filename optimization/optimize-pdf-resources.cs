// Optimize PDF Resources to Reduce File Size
//
// Loads a PDF document, calls OptimizeResources to shrink images, fonts and other resources, and
// saves the optimized file.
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
        const string outputPath = "OptimizedResources.pdf";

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
                // Reduce file size by optimizing images, fonts, etc.
                doc.OptimizeResources();

                // Save the optimized document as PDF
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