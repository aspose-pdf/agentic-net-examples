// Export PDF Form Fields to JSON
//
// Loads a PDF document, enumerates all form fields with their values, and exports the collected
// form data to a JSON file (used as an FDF replacement).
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
        const string inputPath = "FormE.pdf";
        const string outputFdf = "FormE_fields.fdf"; // JSON will be written to this file

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Enumerate all form fields and write their names and values to the console
            Console.WriteLine("Form fields in the document:");
            foreach (Field field in doc.Form.Fields)
            {
                // Use PartialName for the field identifier and Value for its content
                string name = field.PartialName;
                string value = field.Value?.ToString() ?? string.Empty;
                Console.WriteLine($"- {name}: {value}");
            }

            // Export the form data to a JSON representation. The core API does not provide
            // direct FDF export, so we use ExportToJson and write the result to the requested file.
            using (FileStream jsonStream = new FileStream(outputFdf, FileMode.Create, FileAccess.Write))
            {
                doc.Form.ExportToJson(jsonStream);
            }
        }

        Console.WriteLine($"All form field data exported to '{outputFdf}'.");
    }
}
