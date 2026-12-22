// Export PDF Form Fields to CSV
//
// Loads a PDF, iterates through all form fields, extracts each field's name and value, and writes
// the results to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputCsv = "fields.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Create the CSV file inside a using block to ensure the stream is closed
            using (StreamWriter csv = new StreamWriter(outputCsv))
            {
                // Write CSV header
                csv.WriteLine("FieldName,FieldValue");

                // Iterate over all form fields in the document
                foreach (Field field in doc.Form)
                {
                    string name = field.PartialName ?? string.Empty;
                    string value = GetFieldValueAsString(field);

                    // Escape commas, quotes and newlines according to CSV rules
                    string escapedName = EscapeCsv(name);
                    string escapedValue = EscapeCsv(value);

                    csv.WriteLine($"{escapedName},{escapedValue}");
                }
            }
        }

        Console.WriteLine($"Form fields exported to '{outputCsv}'.");
    }

    // Convert any supported form field to a string representation
    static string GetFieldValueAsString(Field field)
    {
        switch (field)
        {
            case TextBoxField txt:
                return txt.Value ?? string.Empty;

            case CheckboxField chk:
                return chk.Checked ? "Checked" : "Unchecked";

            case RadioButtonOptionField rad:
                // For a radio button option the selected value is stored in the parent RadioButtonField.
                // Here we simply return the option's export value.
                return rad.Value ?? string.Empty;

            case ListBoxField list:
                // ListBoxField does not expose an Items collection. Selected entries are indicated
                // by the Selected flag on each Option in the Options collection.
                if (list.Options == null)
                    return string.Empty;

                var selectedNames = list.Options
                                         .Cast<Option>()
                                         .Where(o => o.Selected)
                                         .Select(o => o.Name) // display text; use o.Value if export value is needed
                                         .Where(v => !string.IsNullOrEmpty(v))
                                         .ToArray();
                return selectedNames.Length > 0 ? string.Join(";", selectedNames) : string.Empty;

            case ComboBoxField combo:
                // ComboBoxField also uses Options; the currently chosen value is available via Value.
                return combo.Value ?? string.Empty;

            default:
                // Fallback for any other field types
                return field.Value?.ToString() ?? string.Empty;
        }
    }

    // Simple CSV escaping: wrap in quotes if needed and double any internal quotes
    static string EscapeCsv(string text)
    {
        if (text.Contains('"') || text.Contains(',') || text.Contains('\n'))
        {
            text = text.Replace("\"", "\"\"");
            return $"\"{text}\"";
        }
        return text;
    }
}
