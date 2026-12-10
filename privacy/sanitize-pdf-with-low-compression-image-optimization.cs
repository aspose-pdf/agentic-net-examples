// Sanitize PDF and Apply Low Compression Image Optimization
//
// The example loads a PDF, compresses its images with high quality (low compression) using
// OptimizationOptions, then removes hidden data such as metadata, JavaScript, and embedded files
// via HiddenDataSanitizer, and saves the sanitized document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF
        using (Document doc = new Document(inputPath))
        {
            // ------------------------------------------------------------
            // 1. Image compression (low compression = higher quality)
            // ------------------------------------------------------------
            var opt = new OptimizationOptions();
            // Enable image compression and set a high quality (low compression)
            opt.ImageCompressionOptions.CompressImages = true;
            opt.ImageCompressionOptions.ImageQuality = 90; // 0‑100, higher = better quality
            // Apply the optimization to the document
            doc.OptimizeResources(opt);

            // ------------------------------------------------------------
            // 2. Hidden data sanitization
            // ------------------------------------------------------------
            // Remove embedded files manually – the option does not exist on the
            // sanitization options class.
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                doc.EmbeddedFiles.Delete();
            }

            var sanitizationOpts = new HiddenDataSanitizationOptions
            {
                RemoveMetadata = true,
                RemoveJavaScriptsAndActions = true // strip JavaScript and actions
            };

            var sanitizer = new HiddenDataSanitizer(sanitizationOpts);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
