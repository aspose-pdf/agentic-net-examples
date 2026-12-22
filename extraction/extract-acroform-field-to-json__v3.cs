// Extract AcroForm Field Value to JSON
//
// Loads a PDF document, reads the 'CustomerName' AcroForm field, and writes its value to a JSON
// file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormC.pdf";
        const string jsonPath = "FormC_CustomerName.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Retrieve the AcroForm field named "CustomerName"
                Field field = doc.Form["CustomerName"] as Field;
                if (field == null)
                {
                    Console.Error.WriteLine("Field 'CustomerName' not found.");
                    return;
                }

                // Get the field's value as a string
                string value = field.Value?.ToString() ?? string.Empty;

                // Create an anonymous object to hold the JSON data
                var jsonObject = new { CustomerName = value };

                // Serialize the object to formatted JSON
                string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON to the output file
                File.WriteAllText(jsonPath, json);
            }

            Console.WriteLine($"Customer name saved to '{jsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
