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
        const string pdfPath = "FormD.pdf";
        const string jsonPath = "FormD_fields.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Prepare a list to hold field name/value pairs
            var fields = new List<Dictionary<string, string>>();

            // Enumerate all form fields via the Form.Fields collection
            foreach (Field field in doc.Form.Fields)
            {
                // Field implements Aspose.Pdf.Forms.Field; retrieve PartialName and Value
                string name = field.PartialName ?? string.Empty;
                string value = field.Value?.ToString() ?? string.Empty;

                fields.Add(new Dictionary<string, string>
                {
                    { "PartialName", name },
                    { "Value", value }
                });
            }

            // Serialize the list to JSON with indentation for readability
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fields, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Form fields exported to '{jsonPath}'.");
    }
}