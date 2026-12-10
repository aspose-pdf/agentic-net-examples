// Flatten Forms and Layers and Sanitize PDF
//
// Loads a PDF, flattens interactive form fields and optional content layers, removes embedded
// files, sanitizes hidden data such as JavaScript, and saves the cleaned document.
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
        const string outputPath = "flattened_sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ---------- Flatten interactive form fields ----------
            // The Document.Form object provides a Flatten() method that merges the appearance of
            // each form field into the page content and removes the interactive field definitions.
            if (doc.Form != null)
            {
                doc.Form.Flatten();
            }

            // ---------- Flatten optional content groups (layers) ----------
            // Layers are stored per page. Iterate each page and flatten every layer.
            foreach (Page page in doc.Pages)
            {
                var layers = page.Layers ?? new System.Collections.Generic.List<Layer>();
                foreach (Layer layer in layers)
                {
                    // The boolean argument indicates whether to clean up the content stream after flattening.
                    layer.Flatten(false);
                }
            }

            // ---------- Remove embedded files (if any) ----------
            // HiddenDataSanitizer does not expose a direct option for embedded files, so we delete them manually.
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                doc.EmbeddedFiles.Delete();
            }

            // ---------- Sanitize the document ----------
            // Configure sanitization to remove JavaScript and actions. The option name is
            // RemoveJavaScriptsAndActions (not RemoveJavaScript/RemoveEmbeddedFiles).
            var options = new HiddenDataSanitizationOptions();
            options.RemoveJavaScriptsAndActions = true;

            var sanitizer = new HiddenDataSanitizer(options);
            sanitizer.Sanitize(doc);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
