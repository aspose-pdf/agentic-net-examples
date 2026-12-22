// Extract AcroForm Field Value to JSON
//
// Demonstrates loading a PDF with Aspose.Pdf, retrieving a specific AcroForm field value, and
// saving that value as a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormE.pdf";
        const string outputPath = "FormE_CustomerName.json";
        const string fieldName = "CustomerName";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Retrieve the AcroForm field by its partial name using the Forms API
                Field field = doc.Form.Fields.FirstOrDefault(f => f.PartialName == fieldName);
                if (field == null)
                {
                    Console.Error.WriteLine($"Field '{fieldName}' not found in the PDF.");
                    return;
                }

                // Get the field value as string
                string value = field.Value?.ToString() ?? string.Empty;

                // Serialize the value to JSON
                var json = JsonSerializer.Serialize(new { CustomerName = value }, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to file
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"Field value saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
