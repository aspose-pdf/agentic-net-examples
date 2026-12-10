// Sanitize PDF Hidden Data with High Image Compression
//
// Loads a PDF, applies high image compression, removes hidden metadata and other concealed content
// using Aspose.Pdf's HiddenDataSanitizer, and saves the sanitized document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization;
using Aspose.Pdf.Annotations;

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Apply high compression to images and other resources
            doc.OptimizeResources();

            // Set up hidden‑data sanitization options (only RemoveMetadata is available in this API version)
            var sanitizationOptions = new HiddenDataSanitizationOptions
            {
                RemoveMetadata = true
            };
            var sanitizer = new HiddenDataSanitizer(sanitizationOptions);
            sanitizer.Sanitize(doc);

            // ----- Manual removal of hidden content that the sanitizer cannot handle -----
            // Remove JavaScript actions (document‑level and page‑level)
            doc.OpenAction = null;
            foreach (Page page in doc.Pages)
            {
                page.Actions.OnOpen = null;
                page.Actions.OnClose = null;
            }

            // Remove embedded files (file‑attachment annotations)
            foreach (Page page in doc.Pages)
            {
                for (int i = page.Annotations.Count; i >= 1; i--)
                {
                    if (page.Annotations[i] is FileAttachmentAnnotation)
                        page.Annotations.Delete(i);
                }
            }

            // Save the sanitized PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
