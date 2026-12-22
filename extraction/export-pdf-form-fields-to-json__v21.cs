// Export PDF Form Fields to JSON
//
// Loads a PDF document, extracts all interactive form fields and their values, and writes the data
// as a formatted JSON file using a FileStream.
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
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "form_fields.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Collect information about each form field
            var fieldsInfo = new List<object>();

            // The Form object holds all interactive fields
            foreach (Field field in pdfDoc.Form.Fields)
            {
                // Basic properties common to all field types
                var fieldData = new
                {
                    Name = field.FullName,
                    Type = field.GetType().Name,
                    Value = GetFieldValue(field)
                };

                fieldsInfo.Add(fieldData);
            }

            // Serialize the collection to JSON
            string json = JsonSerializer.Serialize(fieldsInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to a file using a FileStream
            using (FileStream fs = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fs))
            {
                writer.Write(json);
            }

            Console.WriteLine($"Form fields exported to '{outputJsonPath}'.");
        }
    }

    // Helper method to extract the value of a field based on its concrete type
    private static object GetFieldValue(Field field)
    {
        switch (field)
        {
            case TextBoxField txt:
                return txt.Value; // TextBox uses Value property
            case CheckboxField chk:
                return chk.Checked; // true/false
            case RadioButtonField rad:
                // RadioButtonField represents the whole group; its Value holds the selected export value
                // If you need the numeric index, use rad.Selected (1‑based)
                // Use null‑coalescing with string conversion for the int fallback
                return rad.Value ?? rad.Selected.ToString(); // Prefer export value, fallback to index as string
            case ListBoxField list:
                // Returns the 1‑based indices of selected items (int[])
                return list.SelectedItems;
            case ComboBoxField combo:
                // ComboBox uses Value for the selected item; Selected (int) is also available
                return combo.Value ?? combo.Selected.ToString();
            case ButtonField btn:
                // Buttons have a caption but no user‑editable value; expose the caption
                return btn.NormalCaption;
            default:
                return null;
        }
    }
}
