// Flatten PDF Form Fields Using Hidden Data Sanitizer
//
// Loads a PDF, configures HiddenDataSanitizationOptions to flatten all form fields, sanitizes the
// document with HiddenDataSanitizer, and saves the sanitized PDF.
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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure hidden‑data sanitization: flatten all form fields
                var options = new HiddenDataSanitizationOptions
                {
                    FlattenForms = true
                };

                // Apply sanitization using the core HiddenDataSanitizer API
                var sanitizer = new HiddenDataSanitizer(options);
                sanitizer.Sanitize(doc);

                // Save the sanitized PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
