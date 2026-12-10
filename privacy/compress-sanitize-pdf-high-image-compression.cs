// Compress and Sanitize PDF with High Image Compression
//
// Demonstrates loading a PDF, applying high‑level image compression without rasterising pages,
// sanitizing hidden data, and saving the optimized document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "compressed_sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ------------------------------------------------------------
            // 1. High‑level image compression using OptimizationOptions
            // ------------------------------------------------------------
            // Start from the predefined "All" preset and then tweak the
            // image‑related settings for high compression while keeping the
            // original page content (no rasterisation).
            OptimizationOptions opt = OptimizationOptions.All();

            // ImageCompressionOptions is read‑only – configure the existing instance
            opt.ImageCompressionOptions.CompressImages = true;   // enable image compression
            opt.ImageCompressionOptions.ImageQuality = 30;       // lower quality → smaller size (0‑100)
            // Optional: choose a specific encoding, e.g. Flate
            // opt.ImageCompressionOptions.Encoding = ImageEncoding.Flate;

            opt.RemoveUnusedObjects = true;    // clean up unused PDF objects
            opt.RemoveUnusedStreams = true;    // clean up unused streams
            // No rasterisation step – pages stay vector based.
            doc.OptimizeResources(opt);

            // ------------------------------------------------------------
            // 2. Sanitize the document (remove potentially unsafe content)
            // ------------------------------------------------------------
            var sanitizerOptions = new HiddenDataSanitizationOptions
            {
                RemoveAnnotations = true,
                RemoveMetadata = true,
                RemoveJavaScriptsAndActions = true
                // RemoveDocumentInfo does not exist in this version – omitted
            };

            // Embedded files are not removed via the options class; delete them directly.
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                doc.EmbeddedFiles.Delete();
            }

            var sanitizer = new HiddenDataSanitizer(sanitizerOptions);
            sanitizer.Sanitize(doc);

            // ------------------------------------------------------------
            // 3. Save the processed PDF
            // ------------------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
