// Load FormE.pdf, extract all form fields and first stamp text, merge results, and output to
// FormE_report.json.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "FormE.pdf";
        const string outputPath = "FormE_report.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Report report = new Report();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Extract all form fields safely
            var form = doc?.Form;
            if (form?.Fields != null && form.Fields.Any())
            {
                foreach (Field field in form.Fields)
                {
                    string name = field.FullName;
                    string value = field.Value?.ToString() ?? string.Empty;
                    report.FormFields.Add(new FormField { Name = name, Value = value });
                }
            }

            // Find the first stamp annotation and get its text
            bool stampFound = false;
            for (int i = 1; i <= doc.Pages.Count && !stampFound; i++) // 1‑based indexing
            {
                Page page = doc.Pages[i];
                foreach (var annot in page.Annotations)
                {
                    if (annot is StampAnnotation stamp)
                    {
                        // Prefer Title, fall back to Contents
                        report.FirstStampText = stamp.Title ?? stamp.Contents ?? string.Empty;
                        stampFound = true;
                        break;
                    }
                }
            }
        }

        // Serialize the merged result to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(report, jsonOptions);
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"Report saved to {outputPath}");
    }

    // DTO for JSON output
    class Report
    {
        public List<FormField> FormFields { get; set; } = new List<FormField>();
        public string FirstStampText { get; set; } = string.Empty;
    }

    class FormField
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
