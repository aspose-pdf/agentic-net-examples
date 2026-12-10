// Sanitize PDF to Remove Hidden Data
//
// Loads a PDF, applies the HiddenDataSanitizer with all sanitization options enabled to strip
// hidden data, and saves the sanitized PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization; // Correct namespace for hidden‑data sanitization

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
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Create options that enable all sanitization features
                var options = HiddenDataSanitizationOptions.All();

                // Initialise the sanitizer with the options
                var sanitizer = new HiddenDataSanitizer(options);

                // Apply sanitization to the document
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
