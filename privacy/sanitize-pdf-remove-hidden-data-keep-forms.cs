// Remove Hidden Data from PDF While Preserving Form Fields
//
// The example loads a PDF, configures hidden‑data sanitization to strip all hidden information but
// keeps form fields intact, and saves the sanitized document.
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
            // Create sanitization options with all default hidden data removal enabled
            HiddenDataSanitizationOptions options = HiddenDataSanitizationOptions.All();

            // Disable form flattening (keep form fields intact)
            options.FlattenForms = false;

            // Apply sanitization using the HiddenDataSanitizer
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}