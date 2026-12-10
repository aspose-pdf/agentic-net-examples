// Sanitize PDF by Flattening Layers
//
// Demonstrates loading a PDF with Aspose.Pdf, configuring HiddenDataSanitizationOptions to flatten
// optional content layers, sanitizing the document, and saving the sanitized PDF.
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
            // Configure hidden data sanitization: flatten any optional content layers
            var sanitizationOptions = new HiddenDataSanitizationOptions
            {
                FlattenLayers = true
            };

            // Create the sanitizer and apply it to the document
            var sanitizer = new HiddenDataSanitizer(sanitizationOptions);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
