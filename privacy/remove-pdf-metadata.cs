// Remove PDF Metadata Using Hidden Data Sanitizer
//
// Demonstrates loading a PDF, configuring HiddenDataSanitizationOptions to strip metadata,
// sanitizing the document, and saving the cleaned file.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure sanitization to remove all metadata (and optionally other hidden data)
            var options = new HiddenDataSanitizationOptions
            {
                RemoveMetadata = true,
                // RemoveEmbeddedFiles = true,
                // RemoveJavaScript = true,
                // RemoveDocumentInfo = true
            };

            // Apply the sanitization using the HiddenDataSanitizer
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
