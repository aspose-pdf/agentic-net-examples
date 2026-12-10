// Sanitize PDF to Remove Hidden Data
//
// Shows how to use Aspose.Pdf's HiddenDataSanitizer with all sanitization options to strip hidden
// information from a PDF and save the cleaned document.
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
        const string outputPath = "sanitized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure sanitization to use all available options
            HiddenDataSanitizationOptions options = HiddenDataSanitizationOptions.All();

            // Create a sanitizer with the configured options
            HiddenDataSanitizer sanitizer = new HiddenDataSanitizer(options);

            // Apply sanitization to the loaded document
            sanitizer.Sanitize(doc);

            // Save the cleaned PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
