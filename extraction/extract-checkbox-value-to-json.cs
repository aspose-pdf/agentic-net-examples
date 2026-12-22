// Extract Checkbox State from PDF to JSON
//
// Shows how to load a PDF with Aspose.Pdf, read the checked state of a checkbox form field named
// "checkbox1", and write that state to a formatted JSON file.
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
        const string jsonPath = "checkbox_state.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Retrieve the checkbox field named "checkbox1"
            CheckboxField checkBox = doc.Form["checkbox1"] as CheckboxField;
            if (checkBox == null)
            {
                Console.Error.WriteLine("CheckBox field 'checkbox1' not found.");
                return;
            }

            // Get the checked state (true = checked, false = unchecked)
            bool isChecked = checkBox.Checked;

            // Create an object to serialize
            var data = new { checkbox1 = isChecked };

            // Serialize to formatted JSON
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(jsonPath, json);
        }

        Console.WriteLine($"Checkbox state saved to '{jsonPath}'.");
    }
}