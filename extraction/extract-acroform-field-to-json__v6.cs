// Load FormF.pdf, retrieve AcroForm field titled CustomerName, and save its value to
// FormF_CustomerName.json.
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
        const string inputPath = "FormF.pdf";
        const string outputPath = "FormF_CustomerName.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Retrieve the AcroForm field named "CustomerName" using the Forms API
                Field customerField = null;
                foreach (Field f in doc.Form.Fields)
                {
                    // The field's identifier can be accessed via PartialName, Name or FullName
                    if (string.Equals(f.PartialName, "CustomerName", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(f.Name, "CustomerName", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(f.FullName, "CustomerName", StringComparison.OrdinalIgnoreCase))
                    {
                        customerField = f;
                        break;
                    }
                }

                if (customerField == null)
                {
                    Console.Error.WriteLine("Field 'CustomerName' not found.");
                    return;
                }

                // Extract the field value as a string
                string value = customerField.Value?.ToString() ?? string.Empty;

                // Serialize the value to JSON
                string json = JsonSerializer.Serialize(
                    new { CustomerName = value },
                    new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON to the output file
                File.WriteAllText(outputPath, json);
            }

            Console.WriteLine($"Customer name saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
