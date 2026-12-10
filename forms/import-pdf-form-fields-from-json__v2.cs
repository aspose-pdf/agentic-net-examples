// Import PDF Form Fields from JSON
//
// Loads a JSON file with form field names and values, applies those values to the corresponding
// fields in an existing PDF (including password fields), and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath    = "input.pdf";
        const string jsonPath   = "fields.json";
        const string outputPath = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"JSON not found: {jsonPath}");
            return;
        }

        // Load field definitions from JSON
        string json = File.ReadAllText(jsonPath);
        FormFieldDefinition[]? fields = JsonSerializer.Deserialize<FormFieldDefinition[]>(json);
        if (fields == null)
        {
            Console.Error.WriteLine("Failed to parse JSON.");
            return;
        }

        // Load PDF, import field values, and save
        using (Document doc = new Document(pdfPath))
        {
            foreach (FormFieldDefinition def in fields)
            {
                // The Form indexer returns a WidgetAnnotation; cast it to Field.
                Field? field = doc.Form[def.Name] as Field;
                if (field == null)
                    continue; // No such field or not a form field.

                switch (field)
                {
                    case TextBoxField txtField:
                        txtField.Value = def.Value;
                        // Password visualisation is defined in the PDF itself; no extra API needed.
                        break;
                    case CheckboxField chkField:
                        // Treat any non‑empty, case‑insensitive "true" as checked.
                        chkField.Checked = def.Value.Equals("true", StringComparison.OrdinalIgnoreCase);
                        break;
                    case RadioButtonField radField:
                        // For radio buttons the Value property holds the selected option.
                        radField.Value = def.Value;
                        break;
                    // Add handling for other field types as required.
                }
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"Form fields imported and saved to '{outputPath}'.");
    }

    // Represents a single form field entry in the JSON file
    private class FormFieldDefinition
    {
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
        // Retained for compatibility; the flag is not required for Aspose.PDF because the field's
        // password appearance is defined in the PDF template itself.
        public bool IsPassword { get; set; }
    }
}
