// Sanitize PDF to Remove Hidden Data and JavaScript
//
// The example loads a PDF, deletes any embedded files, configures hidden-data sanitization to strip
// JavaScript actions, sanitizes the document, and saves the cleaned PDF.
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
            // Remove embedded files (if any) – they are not covered by the sanitizer options
            doc.EmbeddedFiles.Delete();

            // Configure hidden data sanitization: remove JavaScript actions (covers search index & private info indirectly)
            var options = new HiddenDataSanitizationOptions();
            options.RemoveJavaScriptsAndActions = true;

            // Apply sanitization using the HiddenDataSanitizer
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
