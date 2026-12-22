// Extract PDF Form Fields and First Stamp Text to JSON
//
// Loads a PDF, extracts all form field names and values, retrieves the text of the first stamp
// annotation, and writes the combined information to a JSON report.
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
    // Simple DTO for JSON serialization
    private class FormFieldInfo
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    private class Report
    {
        public List<FormFieldInfo> FormFields { get; set; }
        public string FirstStampText { get; set; }
    }

    static void Main()
    {
        const string inputPdfPath = "FormF.pdf";
        const string outputJsonPath = "FormF_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Extract form fields
            var fields = new List<FormFieldInfo>();
            foreach (var field in doc.Form.Fields)
            {
                // Some field types may not have a direct string value; use ToString() as fallback
                string value = field.Value?.ToString() ?? string.Empty;
                fields.Add(new FormFieldInfo { Name = field.FullName, Value = value });
            }

            // Extract the text of the first Stamp annotation encountered
            string firstStampText = null;
            for (int i = 1; i <= doc.Pages.Count; i++) // 1‑based page indexing
            {
                Page page = doc.Pages[i];
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is StampAnnotation stamp)
                    {
                        // The textual content of a stamp is stored in the Contents property
                        firstStampText = stamp.Contents;
                        break;
                    }
                }
                if (firstStampText != null)
                    break;
            }

            // Prepare the report object
            Report report = new Report {
                FormFields = fields,
                FirstStampText = firstStampText ?? string.Empty
            };

            // Serialize to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(report, jsonOptions);

            // Write JSON to file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Report generated: {outputJsonPath}");
        }
    }
}