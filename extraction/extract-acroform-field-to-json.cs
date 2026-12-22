// Extract AcroForm Field Value to JSON
//
// Shows how to load a PDF with Aspose.Pdf, read a specific AcroForm text field, and write the
// field's value to a JSON file.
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
        const string inputPath = "FormA.pdf";
        const string outputPath = "FormA_CustomerName.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the AcroForm field named "CustomerName"
            var field = doc.Form["CustomerName"];
            if (field == null)
            {
                Console.Error.WriteLine("AcroForm field 'CustomerName' not found.");
                return;
            }

            // Cast to TextBoxField to access its Value property
            var textField = field as TextBoxField;
            string fieldValue = textField?.Value ?? string.Empty;

            // Create an anonymous object to hold the field value
            var jsonObject = new { CustomerName = fieldValue };

            // Serialize the object to JSON with indentation
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Field value saved to '{outputPath}'.");
        }
    }
}