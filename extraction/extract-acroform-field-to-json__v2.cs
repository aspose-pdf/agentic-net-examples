// Extract CustomerName Field from PDF and Save as JSON
//
// Loads a PDF document, reads the value of the AcroForm text box named 'CustomerName', and writes
// that value to a JSON file.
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
        const string pdfPath  = "FormB.pdf";
        const string jsonPath = "FormB_CustomerName.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the AcroForm field named "CustomerName"
            var field = doc.Form["CustomerName"] as TextBoxField;
            if (field == null)
            {
                Console.Error.WriteLine("Field 'CustomerName' not found or is not a text box.");
                return;
            }

            string customerName = field.Value;

            // Serialize the value to JSON
            string json = JsonSerializer.Serialize(
                new { CustomerName = customerName },
                new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Customer name saved to '{jsonPath}'.");
    }
}