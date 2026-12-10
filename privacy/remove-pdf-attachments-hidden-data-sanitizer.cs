// Remove PDF Attachments Using Hidden Data Sanitizer
//
// Demonstrates loading a PDF, configuring HiddenDataSanitizationOptions to strip embedded
// attachments, applying the sanitizer, and saving the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization; // Hidden data sanitizer namespace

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
            // Configure sanitization to remove all embedded attachments
            var options = new HiddenDataSanitizationOptions
            {
                RemoveAttachments = true
                // other options keep their defaults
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
