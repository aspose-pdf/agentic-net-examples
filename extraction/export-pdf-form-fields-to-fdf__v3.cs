// Export PDF Form Fields to FDF
//
// Loads a PDF document, enumerates its form fields, displays each field's name and value, and saves
// all field data to an FDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class ExportFormFieldsToFdf
{
    static void Main()
    {
        const string inputPdf = "FormC.pdf";
        const string outputFdf = "FormC_fields.fdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Ensure the document contains a form
                if (doc.Form == null || doc.Form.Fields == null || doc.Form.Fields.Count() == 0)
                {
                    Console.WriteLine("No form fields found in the document.");
                }
                else
                {
                    Console.WriteLine($"Found {doc.Form.Fields.Count()} form field(s):");

                    // Enumerate each form field and display its name and current value
                    foreach (var field in doc.Form.Fields)
                    {
                        // All field types expose their current value via the Value property
                        string valueStr = field.Value?.ToString() ?? "<null>";
                        Console.WriteLine($"- Name: {field.FullName}, Value: {valueStr}");
                    }
                }

                // Export all form field data to an FDF file. The format is inferred from the .fdf extension.
                doc.Save(outputFdf);
                Console.WriteLine($"Form data exported to FDF: {outputFdf}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
