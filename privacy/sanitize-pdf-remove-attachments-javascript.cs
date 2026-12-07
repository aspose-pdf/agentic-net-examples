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
                // Configure hidden‑data sanitization to remove both attachments and JavaScript/actions
                var options = new HiddenDataSanitizationOptions
                {
                    RemoveAttachments = true,
                    RemoveJavaScriptsAndActions = true
                };

                // Apply the sanitization options to the document
                var sanitizer = new HiddenDataSanitizer(options);
                sanitizer.Sanitize(doc);

                // Save the sanitized PDF (PDF format by default)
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
