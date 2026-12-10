// Remove Annotations, Flatten Forms, and Sanitize PDF
//
// Loads a PDF, clears all annotations, flattens form fields into static content, sanitizes hidden
// data, and saves the cleaned document.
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
                // 1. Remove all annotations by clearing the Annotations collection of each page
                foreach (Page page in doc.Pages)
                {
                    page.Annotations.Clear();
                }

                // 2. Flatten all form fields so they become static content
                //    The core API exposes this via the Form object.
                doc.Form?.Flatten();

                // 3. Sanitize the PDF to eliminate other hidden data.
                //    Use HiddenDataSanitizer if the Document.Sanitize() method is not available in the
                //    referenced Aspose.Pdf version.
                var options = new HiddenDataSanitizationOptions
                {
                    // Annotations have already been removed, but the option can be kept for completeness.
                    RemoveAnnotations = true
                };
                var sanitizer = new HiddenDataSanitizer(options);
                sanitizer.Sanitize(doc);

                // 4. Save the processed PDF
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
