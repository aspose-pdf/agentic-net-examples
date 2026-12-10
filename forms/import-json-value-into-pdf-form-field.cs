// Import JSON Value into PDF Form Field
//
// Shows how to load a PDF, read a value from a JSON file stream, and set a specified form field
// using Aspose.Pdf.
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
        // Paths to the input PDF, JSON data, and output PDF
        const string pdfPath = "input.pdf";
        const string jsonPath = "data.json";
        const string outputPath = "output.pdf";

        // Name of the PDF form field to update
        const string pdfFieldName = "CustomerName";

        // Name of the JSON property that provides the value
        const string jsonFieldName = "name";

        // Verify files exist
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

        // Load the JSON value from a FileStream
        string jsonValue;
        using (FileStream jsonStream = File.OpenRead(jsonPath))
        using (JsonDocument jsonDoc = JsonDocument.Parse(jsonStream))
        {
            if (!jsonDoc.RootElement.TryGetProperty(jsonFieldName, out JsonElement element))
            {
                Console.Error.WriteLine($"JSON does not contain property '{jsonFieldName}'.");
                return;
            }
            jsonValue = element.GetString();
        }

        // Load the PDF, set the form field, and save
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Ensure the target form field exists
            if (!pdfDoc.Form.HasField(pdfFieldName))
            {
                Console.Error.WriteLine($"PDF does not contain form field '{pdfFieldName}'.");
                return;
            }

            // Retrieve the field; the Form indexer returns a WidgetAnnotation, so cast to Field
            Field? field = pdfDoc.Form[pdfFieldName] as Field;
            if (field == null)
            {
                Console.Error.WriteLine($"Field '{pdfFieldName}' could not be retrieved as a form field.");
                return;
            }

            // Most common case is a TextBoxField
            if (field is TextBoxField textBox)
            {
                textBox.Value = jsonValue;
            }
            else if (field is CheckboxField checkBox)
            {
                // For check boxes, treat any non‑empty string as checked
                checkBox.Checked = !string.IsNullOrEmpty(jsonValue);
            }
            else if (field is RadioButtonOptionField radio)
            {
                // For radio buttons, set the selected option name
                radio.Value = jsonValue;
            }
            else
            {
                // Fallback: try to set the generic Value property via reflection
                var prop = field.GetType().GetProperty("Value");
                if (prop != null && prop.CanWrite)
                {
                    prop.SetValue(field, jsonValue);
                }
                else
                {
                    Console.Error.WriteLine($"Field '{pdfFieldName}' is of unsupported type {field.GetType().Name}.");
                    return;
                }
            }

            // Save the updated PDF
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Field '{pdfFieldName}' updated with JSON value and saved to '{outputPath}'.");
    }
}
