// Import JSON Data into PDF Form Fields with Source Tracking
//
// Loads a PDF template, reads field values from a JSON file, assigns them to matching text box form
// fields, and records the source using the AlternateName property.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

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
        const string pdfPath = "template.pdf";
        const string jsonPath = "data.json";
        const string outputPath = "filled.pdf";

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

        // Load JSON data into a dictionary (field name -> value)
        string jsonText = File.ReadAllText(jsonPath);
        var fieldValues = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonText);
        if (fieldValues == null)
        {
            Console.Error.WriteLine("Failed to parse JSON.");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // For each entry, locate the form field and set its value
            foreach (var kvp in fieldValues)
            {
                // Attempt to retrieve the field by name; cast to TextBoxField (common for text input)
                if (doc.Form[kvp.Key] is TextBoxField txtField)
                {
                    txtField.Value = kvp.Value;               // import value from JSON
                    // Use AlternateName to store the source identifier (no Source property exists).
                    txtField.AlternateName = "ImportedFromJson"; // source tracking
                }
                else
                {
                    Console.WriteLine($"Field '{kvp.Key}' not found or not a TextBoxField.");
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with imported values saved to '{outputPath}'.");
    }
}
