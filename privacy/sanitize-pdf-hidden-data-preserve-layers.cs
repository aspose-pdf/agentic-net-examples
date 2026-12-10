// Sanitize PDF Hidden Data While Preserving Layers
//
// Loads a PDF, creates a HiddenDataSanitizationOptions object with all features enabled, disables
// layer flattening, sanitizes the document to remove hidden data, and saves the cleaned PDF.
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
        const string outputPath = "sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Create sanitization options with all features enabled
            var options = HiddenDataSanitizationOptions.All();

            // Disable flattening of layers during sanitization
            options.FlattenLayers = false;

            // Apply sanitization to the document using the HiddenDataSanitizer
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
