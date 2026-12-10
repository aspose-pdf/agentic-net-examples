// Import PDF Form Fields from JSON
//
// Demonstrates loading a PDF, reading field values from a JSON file, and populating the matching
// form fields in the PDF before saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "fieldData.json";
        const string outputPdfPath = "output.pdf";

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

        using (Document doc = new Document(pdfPath))
        {
            string jsonContent = File.ReadAllText(jsonPath);
            using (JsonDocument jsonDoc = JsonDocument.Parse(jsonContent))
            {
                foreach (JsonProperty prop in jsonDoc.RootElement.EnumerateObject())
                {
                    string fieldName = prop.Name;
                    string fieldValue = prop.Value.GetString() ?? string.Empty;

                    // Retrieve the form field as a Field object (not WidgetAnnotation).
                    Field? field = doc.Form[fieldName] as Field;
                    if (field != null)
                    {
                        field.Value = fieldValue;
                    }
                    else
                    {
                        Console.WriteLine($"Warning: Form field '{fieldName}' not found in the PDF.");
                    }
                }
            }

            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with imported form field(s) saved to '{outputPdfPath}'.");
    }
}
