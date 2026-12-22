// Export PDF Form Fields to JSON
//
// Loads a PDF document, enumerates its form fields, and writes each field's PartialName and Value
// to a JSON file.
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
        const string pdfPath = "FormB.pdf";
        const string jsonPath = "FormB_fields.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Prepare a list to hold field name/value pairs
            var fieldPairs = new List<Dictionary<string, string>>();

            // Iterate over the form fields collection (Aspose.Pdf.Forms.Field)
            foreach (Field field in doc.Form.Fields)
            {
                var pair = new Dictionary<string, string>
                {
                    ["PartialName"] = field.PartialName,
                    ["Value"] = field.Value?.ToString() ?? string.Empty
                };
                fieldPairs.Add(pair);
            }

            // Serialize the list to JSON with indentation for readability
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fieldPairs, jsonOptions);

            // Write the JSON output to the target file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Form fields exported to '{jsonPath}'.");
    }
}