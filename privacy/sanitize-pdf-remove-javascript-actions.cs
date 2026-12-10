// Sanitize PDF by Removing JavaScript and Actions
//
// Loads a PDF, configures HiddenDataSanitizationOptions to strip all JavaScript and action objects,
// sanitizes the document, and saves the cleaned PDF.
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
            // Remove any embedded files before sanitization (optional but common)
            doc.EmbeddedFiles?.Delete();

            // Configure sanitization: remove JavaScript and all actions in one flag
            var options = new HiddenDataSanitizationOptions
            {
                RemoveJavaScriptsAndActions = true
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
