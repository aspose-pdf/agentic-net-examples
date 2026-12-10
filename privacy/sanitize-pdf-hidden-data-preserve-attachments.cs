// Sanitize PDF Hidden Data While Preserving Attachments
//
// Loads a PDF, configures hidden‑data sanitization to keep attachments, sanitizes the document, and
// saves the cleaned file. Demonstrates using Aspose.Pdf's HiddenDataSanitizer with custom options.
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
            // Create sanitization options with all categories enabled
            var options = HiddenDataSanitizationOptions.All(); // static method returns a fully‑configured instance
            options.RemoveAttachments = false; // disable removal of attachments

            // Apply sanitization using the HiddenDataSanitizer
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
