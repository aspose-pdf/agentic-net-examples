// Extract Form Fields and First Stamp Text from PDF
//
// Loads a PDF, extracts all form field names, types and values, finds the first stamp annotation
// and captures its text, then writes the combined data to a JSON report.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Forms; // <-- added for Field and concrete form types

class Report
{
    public List<Dictionary<string, object>> FormFields { get; set; } = new List<Dictionary<string, object>>();
    public string FirstStampText { get; set; }
}

class Program
{
    static void Main()
    {
        const string pdfPath = "FormG.pdf";
        const string jsonPath = "FormG_report.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        Report report = new Report();

        // Load PDF with deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // ---- Extract form fields ----
            foreach (var field in doc.Form.Fields)
            {
                var fieldInfo = new Dictionary<string, object>
                {
                    ["Name"] = field.FullName,
                    ["Type"] = field.GetType().Name,
                    ["Value"] = GetFieldValue(field)
                };
                report.FormFields.Add(fieldInfo);
            }

            // ---- Extract first stamp annotation text ----
            bool stampFound = false;
            for (int i = 1; i <= doc.Pages.Count && !stampFound; i++) // 1‑based indexing
            {
                Page page = doc.Pages[i];
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is StampAnnotation stamp)
                    {
                        // Prefer Title; fall back to Contents
                        report.FirstStampText = stamp.Title ?? stamp.Contents;
                        stampFound = true;
                        break;
                    }
                }
            }
        }

        // Serialize report to JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(report, jsonOptions);
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Report written to '{jsonPath}'.");
    }

    // Helper to obtain a string representation of a form field's value
    static string GetFieldValue(Field field) // Field is from Aspose.Pdf.Forms
    {
        switch (field)
        {
            case TextBoxField txt:
                return txt.Value;
            case CheckboxField chk: // correct class name (lowercase 'b')
                return chk.Checked.ToString();
            case RadioButtonField rad:
                return rad.Value;
            case ListBoxField list:
                return string.Join(", ", list.SelectedItems);
            case ComboBoxField combo:
                return combo.Value;
            case SignatureField sig:
                return sig.Value?.ToString() ?? string.Empty;
            default:
                return field.Value?.ToString() ?? string.Empty;
        }
    }
}
