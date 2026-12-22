// Load FormD.pdf, retrieve AcroForm field titled CustomerName, and save its value to
// FormD_CustomerName.json.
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
        const string pdfPath = "FormD.pdf";
        const string jsonPath = "FormD_CustomerName.json";
        const string fieldName = "CustomerName";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Ensure the document actually contains an AcroForm and the requested field
                if (doc.Form == null || !doc.Form.HasField(fieldName))
                {
                    Console.Error.WriteLine($"AcroForm field '{fieldName}' not found.");
                    return;
                }

                // Retrieve the field; it could be any type of form field (e.g., TextBoxField)
                var field = doc.Form[fieldName] as TextBoxField;
                if (field == null)
                {
                    Console.Error.WriteLine($"Field '{fieldName}' is not a text box.");
                    return;
                }

                // Get the field's value
                string fieldValue = field.Value?.ToString() ?? string.Empty;

                // Serialize the value to JSON
                var json = JsonSerializer.Serialize(
                    new { CustomerName = fieldValue },
                    new JsonSerializerOptions { WriteIndented = true }
                );

                // Write JSON to file
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Field value saved to '{jsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
