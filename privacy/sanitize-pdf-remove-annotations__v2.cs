// Sanitize PDF by Removing Annotations
//
// Loads a PDF, uses Aspose.Pdf's HiddenDataSanitizer to strip hidden data like annotations, and
// saves the cleaned PDF.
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
                // Sanitize hidden data (e.g., remove annotations). Use HiddenDataSanitizer which is available in core API.
                var sanitizerOptions = new HiddenDataSanitizationOptions
                {
                    RemoveAnnotations = true
                };
                var sanitizer = new HiddenDataSanitizer(sanitizerOptions);
                sanitizer.Sanitize(doc);

                // NOTE: In recent versions of Aspose.PDF the properties 'ConvertPagesToImages' and 'ImageDpi' were removed from PdfSaveOptions.
                // If rasterizing pages to images is required, use the Document.Convert method or the ImageDevice API.
                // For the purpose of this example we simply save the sanitized PDF.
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
