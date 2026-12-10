// Sanitize PDF and Apply High Image Compression
//
// Loads a PDF, aggressively compresses embedded images, removes search index and private
// information, and saves the sanitized document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized_compressed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // High compression of embedded images – OptimizeResources applies aggressive
            // compression to all image resources in the document.
            doc.OptimizeResources();

            // Configure hidden‑data sanitization to remove search index and private info.
            var sanitizationOptions = new HiddenDataSanitizationOptions
            {
                RemoveSearchIndexAndPrivateInfo = true
            };
            var sanitizer = new HiddenDataSanitizer(sanitizationOptions);
            sanitizer.Sanitize(doc);

            // Save the processed PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
