// Extract CustomerName Field from PDF to JSON
//
// Loads a PDF document, retrieves the AcroForm text field named "CustomerName", and writes its
// value to a formatted JSON file.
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
        const string pdfPath = "FormH.pdf";
        const string jsonPath = "FormH_CustomerName.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the AcroForm field named "CustomerName"
            // The field collection is accessed via doc.Form
            // Cast to TextBoxField (common type for text input fields)
            var field = doc.Form["CustomerName"] as TextBoxField;
            if (field == null)
            {
                Console.Error.WriteLine("Field 'CustomerName' not found or is not a text box.");
                return;
            }

            string value = field.Value;

            // Create an anonymous object to hold the value for JSON serialization
            var jsonObject = new { CustomerName = value };

            // Serialize the object to formatted JSON
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON to the output file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Customer name saved to '{jsonPath}'.");
    }
}