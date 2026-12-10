// Sanitize PDF by Removing Annotations and Metadata
//
// Loads a PDF, removes all annotations and metadata using hidden‑data sanitization, and saves the
// cleaned file.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, apply hidden‑data sanitization to remove annotations and metadata, then save.
        using (Document doc = new Document(inputPath))
        {
            // Set up sanitization options.
            var options = new HiddenDataSanitizationOptions
            {
                RemoveAnnotations = true,
                RemoveMetadata    = true
            };

            // Perform sanitization.
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
