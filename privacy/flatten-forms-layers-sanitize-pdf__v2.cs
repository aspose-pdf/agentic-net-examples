// Flatten Forms and Layers, Then Sanitize PDF
//
// Loads a PDF, flattens interactive form fields and optional‑content groups (layers), removes
// embedded files, sanitizes hidden data, and saves the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security.HiddenDataSanitization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Flatten interactive form fields (if a form is present)
                if (doc.Form != null)
                {
                    doc.Form.Flatten();
                }

                // Flatten optional‑content groups (layers) on each page
                foreach (Page page in doc.Pages)
                {
                    List<Layer> layers = page.Layers ?? new List<Layer>();
                    foreach (Layer layer in layers)
                    {
                        // false = keep the original content stream; true would clean it up
                        layer.Flatten(false);
                    }
                }

                // Remove embedded files before sanitization (HiddenDataSanitizationOptions has no direct flag)
                if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
                {
                    doc.EmbeddedFiles.Delete();
                }

                // Sanitize the document – remove annotations, hidden data, JavaScript, metadata, etc.
                var options = new HiddenDataSanitizationOptions
                {
                    RemoveAnnotations = true,
                    RemoveMetadata = true,
                    // Use the correct property to strip JavaScript and actions
                    RemoveJavaScriptsAndActions = true
                };
                var sanitizer = new HiddenDataSanitizer(options);
                sanitizer.Sanitize(doc);

                // Save the processed PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
