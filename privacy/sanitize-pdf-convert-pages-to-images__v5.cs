// Sanitize PDF by Converting Pages to Images (96 DPI)
//
// Loads a PDF, configures hidden‑data sanitization to convert each page to an image at 96 DPI,
// sanitizes the document, and saves the sanitized PDF.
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Configure hidden‑data sanitizer to convert pages to images at 96 DPI
            var options = new HiddenDataSanitizationOptions
            {
                ConvertPagesToImages = true,
                ImageDpi = 96
            };

            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
