// Load FormC.pdf, enumerate Document.Form fields, and export all PartialName and Value pairs to
// FormC_fields.json.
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
        const string pdfPath = "FormC.pdf";
        const string jsonPath = "FormC_fields.json";

        // Verify the PDF exists before proceeding
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Prepare a collection to hold PartialName/Value pairs
        var fieldData = new List<Dictionary<string, string>>();

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Enumerate all form fields in the document
            foreach (var field in doc.Form.Fields)
            {
                var entry = new Dictionary<string, string>
                {
                    ["PartialName"] = field.PartialName,
                    // Convert the field value to string; handle nulls gracefully
                    ["Value"] = field.Value?.ToString() ?? string.Empty
                };
                fieldData.Add(entry);
            }
        }

        // Serialize the collection to pretty‑printed JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(fieldData, jsonOptions);

        // Write the JSON to the output file
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Exported {fieldData.Count} form fields to '{jsonPath}'.");
    }
}