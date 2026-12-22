// Extract PDF Form Fields and First Stamp Text
//
// Loads a PDF, reads all interactive form fields and the text of the first stamp annotation, then
// writes the combined data to a JSON report.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormC.pdf";
        const string outputJson = "FormC_report.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // ---------- Extract form fields ----------
            var formFields = new Dictionary<string, string>();

            // The Form collection holds all interactive fields
            foreach (Field field in doc.Form)
            {
                // Use FullName as the key; Value may be null for some field types
                string value = field.Value?.ToString() ?? string.Empty;
                formFields[field.FullName] = value;
            }

            // ---------- Extract first stamp annotation text ----------
            string firstStampText = string.Empty;
            bool stampFound = false;

            // Pages are 1‑based; iterate correctly
            for (int i = 1; i <= doc.Pages.Count && !stampFound; i++)
            {
                Page page = doc.Pages[i];
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is StampAnnotation stamp)
                    {
                        // Prefer Title; fall back to Contents if Title is empty
                        firstStampText = !string.IsNullOrEmpty(stamp.Title) ? stamp.Title : stamp.Contents ?? string.Empty;
                        stampFound = true;
                        break;
                    }
                }
            }

            // ---------- Merge results into a report object ----------
            var report = new
            {
                FormFields = formFields,
                FirstStampText = firstStampText
            };

            // Serialize to JSON with indentation for readability
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputJson, json);
        }

        Console.WriteLine($"Report generated: {outputJson}");
    }
}