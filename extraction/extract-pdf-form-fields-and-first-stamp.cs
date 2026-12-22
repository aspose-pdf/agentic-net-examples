// Load FormB.pdf, extract all form fields and first stamp text, merge results, and output to
// FormB_report.json.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormB.pdf";
        const string outputJson = "FormB_report.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Extract all form fields into a dictionary (field name -> value)
            var formFields = new Dictionary<string, string>();
            foreach (Field field in doc.Form)
            {
                string name = field.FullName ?? string.Empty;
                string value = field.Value?.ToString() ?? string.Empty;
                formFields[name] = value;
            }

            // Find the first stamp annotation and retrieve its text (Title or Contents)
            string firstStampText = null;
            for (int i = 1; i <= doc.Pages.Count && firstStampText == null; i++) // 1‑based indexing
            {
                Page page = doc.Pages[i];
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is StampAnnotation stamp)
                    {
                        // Prefer Title; fall back to Contents if Title is null/empty
                        firstStampText = !string.IsNullOrEmpty(stamp.Title) ? stamp.Title : stamp.Contents;
                        break;
                    }
                }
            }

            // Prepare the report object
            var report = new
            {
                FormFields = formFields,
                FirstStampText = firstStampText ?? string.Empty
            };

            // Serialize to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(report, jsonOptions);

            // Write the JSON report to the output file
            File.WriteAllText(outputJson, json);
        }

        Console.WriteLine($"Report generated: {outputJson}");
    }
}