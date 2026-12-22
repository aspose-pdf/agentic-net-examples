// Extract CustomerName Field from PDF to JSON
//
// Loads a PDF document, retrieves the AcroForm text field named "CustomerName", and writes its
// value to a JSON file.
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
        const string inputPdfPath = "FormG.pdf";
        const string outputJsonPath = "FormG_CustomerName.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve the AcroForm field named "CustomerName"
            // The field is expected to be a TextBoxField (text input)
            TextBoxField customerField = doc.Form["CustomerName"] as TextBoxField;

            if (customerField == null)
            {
                Console.Error.WriteLine("Field 'CustomerName' not found or is not a text box.");
                return;
            }

            // Get the field value
            string customerName = customerField.Value;

            // Prepare an object to serialize as JSON
            var jsonObject = new
            {
                CustomerName = customerName
            };

            // Serialize to JSON with indentation for readability
            string jsonString = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON string to the output file
            File.WriteAllText(outputJsonPath, jsonString);
        }

        Console.WriteLine($"Customer name saved to '{outputJsonPath}'.");
    }
}