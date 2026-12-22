// Extract PDF Form Fields and First Stamp Text to JSON
//
// The example loads a PDF document, extracts all form field names, values and types, retrieves the
// text of the first stamp annotation, and writes the combined information to a JSON report file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "FormA.pdf";
        const string outputPath = "FormA_report.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ---------- Extract form fields ----------
            var formFields = new List<object>();

            // Iterate over all fields in the document's form
            foreach (var field in doc.Form.Fields)
            {
                // Capture field name, value (as string), and type name
                formFields.Add(new
                {
                    Name  = field.FullName,
                    Value = field.Value?.ToString(),
                    Type  = field.GetType().Name
                });
            }

            // ---------- Extract first stamp annotation text ----------
            string firstStampText = null;

            // Pages are 1‑based; iterate accordingly
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Examine each annotation on the page
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is StampAnnotation stamp)
                    {
                        // Prefer Title, fall back to Contents
                        firstStampText = stamp.Title ?? stamp.Contents ?? string.Empty;
                        break;
                    }
                }

                if (firstStampText != null)
                    break; // stop after finding the first stamp
            }

            // ---------- Build report object ----------
            var report = new
            {
                FormFields      = formFields,
                FirstStampText  = firstStampText ?? string.Empty
            };

            // Serialize to pretty‑printed JSON
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Report generated: {outputPath}");
    }
}