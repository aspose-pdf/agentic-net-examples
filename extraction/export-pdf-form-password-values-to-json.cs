// Export PDF Form Fields to JSON with Password Values
//
// Shows how to export all form fields from a PDF document to a JSON file using
// ExportFieldsToJsonOptions with the ExportPasswordValue flag enabled.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // needed for Form related extensions

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "fields.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Configure export options: only export password values
            ExportFieldsToJsonOptions jsonOptions = new ExportFieldsToJsonOptions
            {
                ExportPasswordValue = true // enable password value export; other options stay at defaults
            };

            // Export all form fields to a JSON file using the Form object and the options
            using (FileStream jsonStream = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
            {
                pdfDoc.Form.ExportToJson(jsonStream, jsonOptions);
            }
        }

        Console.WriteLine($"Form fields exported to JSON: {outputJsonPath}");
    }
}
