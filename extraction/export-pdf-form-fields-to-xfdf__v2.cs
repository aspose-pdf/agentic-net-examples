// Export PDF Form Fields to XFDF
//
// Loads a PDF document, enumerates all form field names and values, and exports the form data to an
// XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "FormA.pdf";
        const string outputPath = "FormA_fields.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Enumerate all form fields and write their names/values to console
                foreach (var field in doc.Form.Fields)
                {
                    Console.WriteLine($"Field Name: {field.FullName}, Value: {field.Value}");
                }

                // Export the form field data (widget annotations) to an XFDF file
                doc.ExportAnnotationsToXfdf(outputPath);
            }

            Console.WriteLine($"Form fields exported to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
