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
    // Simple DTO for JSON serialization
    private class FieldInfo
    {
        public string PartialName { get; set; }
        public string Value { get; set; }

        // Initialise properties to satisfy non‑nullable warnings
        public FieldInfo()
        {
            PartialName = string.Empty;
            Value = string.Empty;
        }
    }

    static void Main()
    {
        const string inputPath = "FormF.pdf";
        const string outputPath = "FormF_fields.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            var fields = new List<FieldInfo>();

            // Enumerate all form fields in the document via the Forms collection
            foreach (Field field in doc.Form.Fields)
            {
                // Resolve a reliable field name (PartialName is preferred, fall back to FullName/Name)
                string name = field.PartialName ?? field.FullName ?? field.Name ?? string.Empty;
                // Some field values may be null; convert to empty string for JSON consistency
                string value = field.Value?.ToString() ?? string.Empty;

                fields.Add(new FieldInfo
                {
                    PartialName = name,
                    Value = value
                });
            }

            // Serialize the list to JSON with indentation
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fields, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }

        Console.WriteLine($"Form fields exported to '{outputPath}'.");
    }
}
