// Export PDF Form Fields to JSON
//
// Loads a PDF document, iterates through its form fields, and writes each field's partial name and
// value to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "FormE.pdf";
        const string outputJsonPath = "FormE_fields.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare a list to hold field name/value pairs
            var fieldData = new List<Dictionary<string, string>>();

            // Enumerate all form fields; Document.Form implements IEnumerable<Field>
            foreach (Field field in doc.Form)
            {
                // Some fields may have null values; convert to empty string for JSON consistency
                string value = field.Value?.ToString() ?? string.Empty;

                // Store the partial name and its value
                var entry = new Dictionary<string, string>
                {
                    { "PartialName", field.PartialName },
                    { "Value", value }
                };
                fieldData.Add(entry);
            }

            // Serialize the list to JSON with indentation for readability
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fieldData, jsonOptions);

            // Write the JSON content to the output file
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Form fields exported to '{outputJsonPath}'.");
    }
}
