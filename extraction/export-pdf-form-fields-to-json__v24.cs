// Export PDF Form Fields to JSON without Password Values
//
// Demonstrates how to export all form fields from a PDF document to a JSON file while omitting
// password field values using ExportFieldsToJsonOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // needed for Form and ExportFieldsToJsonOptions

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJson = "fields.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure export options: omit password field values
                ExportFieldsToJsonOptions jsonOptions = new ExportFieldsToJsonOptions
                {
                    ExportPasswordValue = false
                };

                // Export all form fields to JSON using the correct Form method
                // The ExportToJson overload accepts a file path and the options object.
                doc.Form.ExportToJson(outputJson, jsonOptions);
                Console.WriteLine($"Form fields exported to '{outputJson}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
