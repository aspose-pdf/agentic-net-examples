// Export PDF Form Fields to Indented JSON
//
// Demonstrates how to export all form fields from a PDF document to a pretty‑printed JSON file
// using Aspose.Pdf's ExportFieldsToJsonOptions with WriteIndented enabled.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // Required for form‑related export options

class Program
{
    static void Main()
    {
        // Input PDF containing form fields
        const string inputPdfPath = "input.pdf";
        // Output JSON file that will contain the exported fields
        const string outputJsonPath = "fields.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Configure export options – enable indented (pretty‑printed) JSON
            ExportFieldsToJsonOptions jsonOptions = new ExportFieldsToJsonOptions
            {
                WriteIndented = true // Only this option is set as required
            };

            // Export all form fields to the specified JSON file using the Form API
            using (FileStream jsonStream = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
            {
                // The correct method is Form.ExportToJson which accepts a stream and the options object
                doc.Form.ExportToJson(jsonStream, jsonOptions);
            }
        }

        Console.WriteLine($"Form fields exported to JSON file: {outputJsonPath}");
    }
}
