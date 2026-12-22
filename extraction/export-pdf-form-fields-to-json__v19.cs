// Export PDF Form Fields to Indented JSON
//
// Loads a PDF document, extracts all form field names, types, and values, and writes them to a
// formatted JSON file using Aspose.Pdf and System.Text.Json.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    // DTO with nullable properties to satisfy non‑nullable warnings
    private class FormFieldInfo
    {
        public string? Name { get; set; }
        public string? FieldType { get; set; }
        public string? Value { get; set; }
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "form_fields.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdfPath}");
            return;
        }

        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Guard against missing or empty form collections
            if (pdfDoc.Form == null || pdfDoc.Form.Fields == null || pdfDoc.Form.Fields.Length == 0)
            {
                Console.WriteLine("No form fields found in the PDF.");
                return;
            }

            List<FormFieldInfo> fieldsInfo = new List<FormFieldInfo>();

            foreach (Field field in pdfDoc.Form.Fields)
            {
                string fieldType = field.GetType().Name;
                string value = GetFieldValue(field);

                fieldsInfo.Add(new FormFieldInfo
                {
                    Name = field.FullName,
                    FieldType = fieldType,
                    Value = value
                });
            }

            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fieldsInfo, jsonOptions);
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Form fields exported to '{outputJsonPath}'.");
        }
    }

    // Centralised extraction of a field's string representation
    private static string GetFieldValue(Field field) => field switch
    {
        TextBoxField txt => txt.Value ?? string.Empty,
        CheckboxField chk => chk.Checked ? "Checked" : "Unchecked",
        RadioButtonField rad => GetRadioButtonValue(rad),
        ListBoxField lst => lst.SelectedItems != null ? string.Join(", ", lst.SelectedItems) : string.Empty,
        ComboBoxField cmb => cmb.Value ?? string.Empty,
        SignatureField sig => sig.Value?.ToString() ?? string.Empty,
        _ => string.Empty
    };

    // Helper for RadioButtonField – returns the option name if available
    private static string GetRadioButtonValue(RadioButtonField radio)
    {
        // Selected is 1‑based; 0 means nothing selected
        if (radio.Selected <= 0 || radio.Options == null)
            return string.Empty;

        foreach (var opt in radio.Options)
        {
            if (opt.Index == radio.Selected)
                return opt.Name ?? string.Empty;
        }
        // Fallback to the numeric index when the name cannot be resolved
        return radio.Selected.ToString();
    }
}
