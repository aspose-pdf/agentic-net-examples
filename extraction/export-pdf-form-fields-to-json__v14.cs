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

class Program
{
    static void Main()
    {
        const string pdfPath = "FormG.pdf";
        const string jsonPath = "FormG_fields.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Prepare a dictionary to hold PartialName -> Value pairs
            var fieldData = new Dictionary<string, string>();

            // Enumerate all form fields in the document
            foreach (Aspose.Pdf.Forms.Field field in doc.Form)
            {
                // Some fields may have null values; treat them as empty strings
                string value = field.Value?.ToString() ?? string.Empty;
                fieldData[field.PartialName] = value;
            }

            // Serialize the dictionary to JSON with indentation for readability
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fieldData, jsonOptions);

            // Write the JSON content to the output file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Form fields exported to '{jsonPath}'.");
    }
}