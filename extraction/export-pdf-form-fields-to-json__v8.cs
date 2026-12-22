// Export PDF Form Fields to JSON
//
// Loads a PDF document, enumerates all form fields, and exports the field names and values to a
// JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormA.pdf";
        const string outputJson = "FormA_fields.json"; // JSON is the supported export format without using Facades

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Enumerate all form fields and display their names and values
                Console.WriteLine("Form fields in the document:");
                foreach (var field in doc.Form?.Fields ?? Array.Empty<Field>())
                {
                    // field is of type Aspose.Pdf.Forms.Field (base class for all form fields)
                    string name = field.FullName ?? field.Name ?? "<unnamed>";
                    string value = field.Value?.ToString() ?? string.Empty;
                    Console.WriteLine($"Name: {name}, Value: {value}");
                }

                // Export the collected field data to a JSON file (the core API supports JSON export)
                using (FileStream jsonStream = new FileStream(outputJson, FileMode.Create, FileAccess.Write))
                {
                    doc.Form.ExportToJson(jsonStream);
                }
                Console.WriteLine($"Field data exported to '{outputJson}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
