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
        const string pdfPath = "input_with_form.pdf";
        const string jsonPath = "field_data.json";
        const string outputPath = "modified_json.pdf";

        // Verify source files exist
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

        // Load JSON containing field name/value pairs into a dictionary
        string jsonContent = File.ReadAllText(jsonPath);
        Dictionary<string, string> fieldValues;
        try
        {
            fieldValues = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to parse JSON: {ex.Message}");
            return;
        }

        // Load PDF with AcroForm
        using (Document doc = new Document(pdfPath))
        {
            // Populate form fields from the JSON dictionary
            if (fieldValues != null)
            {
                foreach (var kvp in fieldValues)
                {
                    string fieldName = kvp.Key;
                    string fieldValue = kvp.Value;

                    if (doc.Form.HasField(fieldName))
                    {
                        // The indexer returns a WidgetAnnotation; cast to Field to access Value
                        Field field = doc.Form[fieldName] as Field;
                        if (field != null)
                        {
                            field.Value = fieldValue;
                        }
                        else
                        {
                            // Fallback for unexpected widget types
                            Console.WriteLine($"Field '{fieldName}' is not a standard form field and cannot be set.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Field '{fieldName}' not found in the PDF form.");
                    }
                }
            }

            // Modify a specific field after the bulk import
            const string fieldToModify = "Name"; // example field name
            const string newValue = "Modified Name";

            if (doc.Form.HasField(fieldToModify))
            {
                Field specificField = doc.Form[fieldToModify] as Field;
                if (specificField != null)
                {
                    specificField.Value = newValue;
                }
                else
                {
                    Console.WriteLine($"Field '{fieldToModify}' exists but is not a standard form field.");
                }
            }
            else
            {
                Console.WriteLine($"Field '{fieldToModify}' not found in the form.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
