// Export PDF Form Fields to XFDF
//
// Loads a PDF document, enumerates all AcroForm fields displaying their names and values, and
// exports the form data to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class ExportFormFields
{
    static void Main()
    {
        const string inputPath = "FormD.pdf";
        const string outputPath = "FormD_fields.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document with deterministic disposal
            using (var doc = new Document(inputPath))
            {
                // Enumerate all AcroForm fields and display their names/values
                foreach (var field in doc.Form.Fields)
                {
                    Console.WriteLine($"{field.FullName} = {field.Value}");
                }

                // Export the form (widget) annotations – which include AcroForm fields – to XFDF.
                // The core API works with streams, not file paths.
                using (var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    doc.ExportAnnotationsToXfdf(fs);
                }
            }

            Console.WriteLine($"Form data exported to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
