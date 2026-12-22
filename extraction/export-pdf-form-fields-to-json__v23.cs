// Export PDF Form Fields to JSON with Indentation and Password Values
//
// Shows how to export all form fields from a PDF document to a formatted JSON file, including the
// values of password fields, using Aspose.Pdf's ExportFieldsToJsonOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // needed for form related operations

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";          // source PDF containing form fields
        const string outputJson = "form_fields.json"; // destination JSON file

        // Verify the input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Configure export options:
            // - WriteIndented   : format JSON with indentation for readability
            // - ExportPasswordValue : include values of password fields in the output
            ExportFieldsToJsonOptions jsonOptions = new ExportFieldsToJsonOptions
            {
                WriteIndented = true,
                ExportPasswordValue = true
            };

            // Export all form fields to the specified JSON file using the Form object.
            // The correct API is Form.ExportToJson which accepts a stream and the options.
            using (FileStream jsonStream = new FileStream(outputJson, FileMode.Create, FileAccess.Write))
            {
                pdfDoc.Form.ExportToJson(jsonStream, jsonOptions);
            }
        }

        Console.WriteLine($"Form fields exported to '{outputJson}'.");
    }
}
