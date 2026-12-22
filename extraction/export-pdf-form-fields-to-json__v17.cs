// Export PDF Form Fields to JSON
//
// Shows how to load a PDF with Aspose.Pdf, read all form fields, capture each field's PartialName
// and value, and write the results to a formatted JSON file.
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
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Dictionary to hold PartialName -> Value pairs
            var fieldValues = new Dictionary<string, string>();

            // Iterate over all form fields in the document using the correct Field type
            foreach (Field field in doc.Form.Fields)
            {
                // Some fields may have null values; treat them as empty strings
                string value = field.Value?.ToString() ?? string.Empty;
                fieldValues[field.PartialName] = value;
            }

            // Serialize the dictionary to pretty‑printed JSON
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fieldValues, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Form fields exported to '{outputJsonPath}'.");
    }
}
