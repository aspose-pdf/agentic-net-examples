// Sanitize PDF by Removing Attachments and Converting Pages to Images
//
// Loads a PDF, removes any embedded attachments, converts each page to a 300 DPI image, and saves
// the sanitized document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization; // Hidden data sanitization classes

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure sanitization: remove attachments, convert pages to images at 300 DPI
            var options = new HiddenDataSanitizationOptions
            {
                RemoveAttachments = true,
                ConvertPagesToImages = true,
                ImageDpi = 300
            };

            // Apply the sanitization options to the document
            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}