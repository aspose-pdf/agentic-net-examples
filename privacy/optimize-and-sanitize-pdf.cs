// Optimize and Sanitize PDF with Image Compression
//
// Shows how to load a PDF, enable all optimization options, lower image quality for higher
// compression, remove private information and metadata, and save the sanitized document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "optimized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Create optimization options with all default optimizations enabled
            OptimizationOptions opt = OptimizationOptions.All();

            // Adjust image compression – lower quality = higher compression
            opt.CompressImages = true;
            opt.ImageQuality = 30; // 0‑100, lower = more aggressive compression

            // Additional sanitization flags
            opt.RemovePrivateInfo = true;
            opt.RemoveUnusedObjects = true;
            opt.RemoveUnusedStreams = true;

            // Apply the optimization options to the document
            doc.OptimizeResources(opt);

            // Simple sanitization: clear annotations and metadata
            foreach (Page page in doc.Pages)
            {
                page.Annotations.Clear();
            }

            doc.RemoveMetadata();
            doc.Info.Clear();
            doc.Metadata.Clear();

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Optimized PDF saved to '{outputPath}'.");
    }
}
