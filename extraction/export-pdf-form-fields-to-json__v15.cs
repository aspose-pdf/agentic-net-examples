// Export PDF Form Fields to JSON
//
// Loads a PDF document, iterates through all form fields, and writes each field's partial name and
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
        const string pdfPath = "FormH.pdf";
        const string jsonPath = "FormH_fields.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Collect PartialName‑Value pairs from all form fields
            var fieldData = new Dictionary<string, string>();

            foreach (Field field in doc.Form.Fields)
            {
                // Some fields may have null values; handle gracefully
                string value = field.Value?.ToString() ?? string.Empty;
                fieldData[field.PartialName] = value;
            }

            // Serialize the dictionary to pretty‑printed JSON
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fieldData, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Form fields exported to '{jsonPath}'.");
    }
}