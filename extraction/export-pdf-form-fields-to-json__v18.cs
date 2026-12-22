// Export PDF Form Fields to JSON
//
// Loads a PDF document, iterates through its form fields, and writes each field's name, value, and
// type to a JSON file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "form_fields.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                var fieldsInfo = new List<FormFieldInfo>();

                foreach (var field in doc.Form.Fields)
                {
                    FormFieldInfo info = new FormFieldInfo {
                        Name = field.FullName,
                        Value = field.Value?.ToString(),
                        Type = field.GetType().Name
                    };
                    fieldsInfo.Add(info);
                }

                string json = JsonSerializer.Serialize(fieldsInfo);
                File.WriteAllText(outputPath, json);
            }

            Console.WriteLine($"Form fields exported to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    class FormFieldInfo
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }
    }
}