// Extract Form Fields and First Stamp Text from PDF
//
// Loads a PDF, extracts all form field names and values, retrieves the text of the first stamp
// annotation, and writes the combined data to a JSON report.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "FormD.pdf";
        const string outputPath = "FormD_report.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Report report = new Report();

        using (Document doc = new Document(inputPath))
        {
            // Extract all form fields
            foreach (Field field in doc.Form)
            {
                string name = field.FullName;
                string value = GetFieldValue(field);
                report.FormFields.Add(new FormField { Name = name, Value = value });
            }

            // Extract the text of the first stamp annotation
            bool stampFound = false;
            for (int i = 1; i <= doc.Pages.Count && !stampFound; i++)
            {
                Page page = doc.Pages[i];
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is StampAnnotation stamp)
                    {
                        report.FirstStampText = stamp.Title ?? stamp.Contents ?? string.Empty;
                        stampFound = true;
                        break;
                    }
                }
            }
        }

        // Serialize the result to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(report, jsonOptions);
        File.WriteAllText(outputPath, json);
        Console.WriteLine($"Report saved to {outputPath}");
    }

    // Helper to obtain a string representation of a form field's value
    static string GetFieldValue(Field field)
    {
        switch (field)
        {
            case TextBoxField txt:
                return txt.Value;
            case CheckboxField chk:
                return chk.Checked ? "Checked" : "Unchecked";
            case RadioButtonField rad:
                // Selected is 1‑based; retrieve the corresponding option's export value
                if (rad.Selected > 0 && rad.Options.Count >= rad.Selected)
                {
                    return rad.Options[rad.Selected].Value;
                }
                return string.Empty;
            case ListBoxField list:
                // SelectedItems holds 1‑based indices; map them to option values
                if (list.SelectedItems != null && list.SelectedItems.Length > 0)
                {
                    var values = new List<string>();
                    foreach (int idx in list.SelectedItems)
                    {
                        if (idx > 0 && list.Options.Count >= idx)
                            values.Add(list.Options[idx].Value);
                    }
                    return string.Join(", ", values);
                }
                return string.Empty;
            case ComboBoxField combo:
                return combo.Value;
            case SignatureField sig:
                return sig.Signature != null ? "Signed" : "Unsigned";
            default:
                return string.Empty;
        }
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
