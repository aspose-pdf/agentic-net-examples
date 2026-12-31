// Export PDF Form Field Border Thickness to JSON
//
// Loads a PDF, iterates over its form fields, extracts each field's border width, and writes a
// name‑to‑thickness map to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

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
        const string pdfPath = "input.pdf";
        const string jsonPath = "borders.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document – Document implements IDisposable
            using (Document doc = new Document(pdfPath))
            {
                // Ensure the document actually contains a form
                if (doc.Form == null || doc.Form.Fields == null)
                {
                    Console.Error.WriteLine("No form fields found in the PDF.");
                    return;
                }

                // Dictionary to hold field name -> border thickness
                var borders = new Dictionary<string, double>();

                foreach (Field field in doc.Form.Fields)
                {
                    // Field name – FullName is preferred, fallback to Name
                    string name = field.FullName ?? field.Name ?? "<unnamed>";

                    // Border thickness – Border may be null; Width defaults to 0 if not set
                    double thickness = field.Border?.Width ?? 0.0;

                    borders[name] = thickness;
                }

                // Serialize the dictionary to JSON with indentation for readability
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(borders, jsonOptions);
                File.WriteAllText(jsonPath, json);

                Console.WriteLine($"Border thickness exported to '{jsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
