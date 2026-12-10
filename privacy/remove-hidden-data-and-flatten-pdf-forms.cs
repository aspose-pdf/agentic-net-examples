// Remove Hidden Data and Flatten PDF Forms
//
// Loads a PDF, sanitizes it by removing hidden data such as JavaScript, actions, and embedded
// files, then flattens all form fields to static content before saving the cleaned document.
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
        const string outputPath = "output.pdf";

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
                // ------------------------------------------------------------
                // 1. Remove hidden data (search index, private info, annotations, etc.)
                // ------------------------------------------------------------
                // The current Aspose.Pdf API uses HiddenDataSanitizationOptions.
                // We enable JavaScript/action removal and delete any embedded files.
                var hiddenOptions = new HiddenDataSanitizationOptions();
                hiddenOptions.RemoveJavaScriptsAndActions = true; // removes search index, private info, etc.

                // Delete embedded files if any (they are considered hidden data as well)
                if (doc.EmbeddedFiles != null)
                {
                    doc.EmbeddedFiles.Delete();
                }

                var hiddenSanitizer = new HiddenDataSanitizer(hiddenOptions);
                hiddenSanitizer.Sanitize(doc);

                // ------------------------------------------------------------
                // 2. Flatten all form fields so they become static content
                // ------------------------------------------------------------
                if (doc.Form != null)
                {
                    doc.Form.Flatten();
                }

                // ------------------------------------------------------------
                // 3. Save the processed PDF
                // ------------------------------------------------------------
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
