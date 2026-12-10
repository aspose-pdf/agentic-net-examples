// Sanitize PDF by Removing JavaScript and Flattening Layers
//
// Shows how to load a PDF, configure hidden‑data sanitization to strip JavaScript/actions and
// flatten optional‑content layers, and then save the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization; // HiddenDataSanitizer and options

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
            // Configure hidden‑data sanitization: remove JavaScript/actions and flatten optional‑content layers
            var options = new HiddenDataSanitizationOptions
            {
                RemoveJavaScriptsAndActions = true,
                FlattenLayers = true
            };

            // Apply the sanitization to the document
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
