// Import PDF Form Field Value from JSON
//
// Loads a PDF, reads a JSON file stream, finds a specific form field by its name, sets the field
// value from the JSON data, and saves the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "fieldData.json";
        const string outputPdfPath = "output.pdf";
        const string targetFieldName = "CustomerName";

        // ------------------------------------------------------------
        // 1. Ensure a sample PDF with the required form field exists.
        // ------------------------------------------------------------
        if (!File.Exists(pdfPath))
        {
            using (var seedDoc = new Document())
            {
                // Add a page.
                var page = seedDoc.Pages.Add();

                // Define a rectangle for the text box field (left, bottom, width, height).
                var fieldRect = new Rectangle(100, 600, 200, 20);
                var textBox = new TextBoxField(page, fieldRect)
                {
                    PartialName = targetFieldName,
                    // Optional: set a default value so the field is visible in the PDF.
                    Value = ""
                };
                seedDoc.Form.Add(textBox);

                // Save the placeholder PDF.
                seedDoc.Save(pdfPath);
            }
        }

        // ------------------------------------------------------------
        // 2. Ensure a JSON file with the target key/value exists.
        // ------------------------------------------------------------
        if (!File.Exists(jsonPath))
        {
            var sampleJson = new
            {
                CustomerName = "John Doe"
            };
            var jsonString = JsonSerializer.Serialize(sampleJson, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, jsonString);
        }

        // ------------------------------------------------------------
        // 3. Load the PDF, read the JSON, and import the field value.
        // ------------------------------------------------------------
        using (Document doc = new Document(pdfPath))
        {
            using (FileStream jsonStream = File.OpenRead(jsonPath))
            using (JsonDocument jsonDoc = JsonDocument.Parse(jsonStream))
            {
                if (jsonDoc.RootElement.TryGetProperty(targetFieldName, out JsonElement fieldValue))
                {
                    // Locate the form field by its PartialName.
                    Field pdfField = doc.Form.Fields.FirstOrDefault(f => f.PartialName == targetFieldName);
                    if (pdfField != null)
                    {
                        // Safely assign the value, handling possible nulls.
                        string valueToSet = fieldValue.GetString() ?? string.Empty;
                        pdfField.Value = valueToSet;
                    }
                    else
                    {
                        Console.Error.WriteLine($"Form field '{targetFieldName}' not found in the PDF.");
                    }
                }
                else
                {
                    Console.Error.WriteLine($"JSON does not contain the key '{targetFieldName}'.");
                }
            }

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with imported form field to '{outputPdfPath}'.");
    }
}
