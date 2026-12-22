// Export PDF Form Field Value to JSON via MemoryStream
//
// Loads a PDF, retrieves a specific text box form field, and serializes its name and value to JSON
// using a MemoryStream.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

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
        const string fieldName = "myField";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the form field by name; cast to the appropriate field type (e.g., TextBoxField)
            var field = doc.Form[fieldName] as TextBoxField;
            if (field == null)
            {
                Console.Error.WriteLine($"Form field '{fieldName}' not found or not a text box.");
                return;
            }

            // Extract the field's value
            string fieldValue = field.Value;

            // Create an anonymous object to hold the JSON data
            var jsonObject = new { FieldName = fieldName, Value = fieldValue };

            // Serialize the object to JSON and write it into a MemoryStream
            using (MemoryStream ms = new MemoryStream())
            {
                JsonSerializer.Serialize(ms, jsonObject);
                ms.Position = 0; // Reset stream position for reading

                // For demonstration, read the JSON back as a string and output it
                using (StreamReader reader = new StreamReader(ms))
                {
                    string json = reader.ReadToEnd();
                    Console.WriteLine(json);
                }
            }
        }
    }
}