// Import JSON Data into PDF AcroForm Fields
//
// Shows how to read a JSON file, map its key‑value pairs to AcroForm fields in a PDF using
// Aspose.Pdf, and save the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "data.json";
        const string outputPath = "imported_json.pdf";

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
        Dictionary<string, string>? fieldData;
        try
        {
            string json = File.ReadAllText(jsonPath);
            fieldData = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            if (fieldData == null)
            {
                Console.Error.WriteLine("JSON deserialization returned null.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read JSON: {ex.Message}");
            return;
        }

        // Load the PDF, fill AcroForm fields, and save
        using (Document doc = new Document(pdfPath))
        {
            Form pdfForm = doc.Form;
            if (pdfForm == null || pdfForm.Count == 0)
            {
                Console.WriteLine("No AcroForm fields found in the PDF.");
            }
            else
            {
                foreach (var kvp in fieldData)
                {
                    // Find the field by its partial name (the name used in the JSON)
                    Field? field = pdfForm.Fields.FirstOrDefault(f => f.PartialName == kvp.Key);
                    if (field != null)
                    {
                        // Most field types expose a Value property that can be set directly
                        field.Value = kvp.Value;
                    }
                    else
                    {
                        Console.WriteLine($"Field '{kvp.Key}' not found in PDF.");
                    }
                }
            }

            // Save the updated PDF (PDF format, no extra SaveOptions needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with imported JSON saved to '{outputPath}'.");
    }
}
