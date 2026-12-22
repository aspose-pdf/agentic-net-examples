// Extract Form Fields and First Stamp Text from PDF
//
// Loads a PDF, reads all AcroForm fields and the text of the first stamp annotation, then writes
// the combined data to a JSON report.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "FormH.pdf";
        const string outputJsonPath = "FormH_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // ---------- Extract form fields ----------
            var formFields = new Dictionary<string, string>();

            // The Form property may be null if the document has no AcroForm
            if (doc.Form != null && doc.Form.Fields != null)
            {
                foreach (var field in doc.Form.Fields)
                {
                    // Field name (FullName) and its current value as string
                    string name = field.FullName ?? string.Empty;
                    string value = field.Value?.ToString() ?? string.Empty;
                    formFields[name] = value;
                }
            }

            // ---------- Extract first stamp annotation text ----------
            string firstStampText = string.Empty;
            bool stampFound = false;

            // Pages are 1‑based; iterate accordingly
            for (int i = 1; i <= doc.Pages.Count && !stampFound; i++)
            {
                Page page = doc.Pages[i];
                if (page.Annotations != null)
                {
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Look for a StampAnnotation
                        if (annot is StampAnnotation stamp)
                        {
                            // The textual content of the stamp (if any)
                            firstStampText = stamp.Contents ?? string.Empty;
                            stampFound = true;
                            break;
                        }
                    }
                }
            }

            // ---------- Build report object ----------
            var report = new
            {
                FormFields = formFields,
                FirstStampText = firstStampText
            };

            // Serialize to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(report, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Report generated: {outputJsonPath}");
        }
    }
}