// Low Compression Image Optimization and PDF Sanitization
//
// The example loads a PDF, applies low‑compression (high‑quality) image optimization using
// OptimizationOptions, sanitizes hidden data with HiddenDataSanitizer, and saves the cleaned
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Optimization;
using Aspose.Pdf.Security.HiddenDataSanitization;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ------------------------------------------------------------
            // Image compression (low compression = high quality)
            // ------------------------------------------------------------
            // Aspose.Pdf does not expose ImageCompressionOptions directly in older
            // versions. The recommended approach is to use OptimizationOptions.
            // Setting ImageQuality to 100 keeps the image quality high (i.e., low
            // compression) while still allowing the optimizer to strip unused
            // resources. ConvertPagesToImages is not applicable here – pages are
            // left as vectors unless explicitly rasterised, which we do not do.
            OptimizationOptions opt = OptimizationOptions.All();
            opt.CompressImages = true;      // enable image compression
            opt.ImageQuality   = 100;       // 0‑100, 100 = lowest compression (best quality)
            opt.RemoveUnusedObjects = true;
            opt.RemoveUnusedStreams = true;
            doc.OptimizeResources(opt);

            // ------------------------------------------------------------
            // Sanitize the document (remove hidden data, scripts, etc.)
            // ------------------------------------------------------------
            // The Document.Sanitize() method is only available in newer releases.
            // For broader compatibility we use the HiddenDataSanitizer class.
            var sanitizerOptions = new HiddenDataSanitizationOptions
            {
                // By default the sanitizer removes hidden streams, metadata, and
                // potentially unsafe content. Adjust options here if you need to
                // preserve specific elements (e.g., annotations).
                RemoveAnnotations = false // keep annotations; set true to strip them
            };
            var sanitizer = new HiddenDataSanitizer(sanitizerOptions);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
