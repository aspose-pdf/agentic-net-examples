// Load FormG.pdf, enumerate Document.Form fields, and export all field data to FormG_fields.xfdf.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "FormG.pdf";
        const string outputPath = "FormG_fields.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Enumerate all form fields and output their names and values
            foreach (var field in doc.Form.Fields)
            {
                Console.WriteLine($"Field: {field.FullName}, Value: {field.Value}");
            }

            // Export the form data (as XFDF) using the core API method
            doc.ExportAnnotationsToXfdf(outputPath);
        }

        Console.WriteLine($"Form data exported to '{outputPath}'.");
    }
}
