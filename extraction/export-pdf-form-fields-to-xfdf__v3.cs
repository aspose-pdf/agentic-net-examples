// Export PDF Form Fields to XFDF
//
// Loads a PDF document, enumerates its form fields to display their names and values, and exports
// all form field data to an XFDF file.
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
        const string inputPath = "FormB.pdf";
        const string xfdfPath = "FormB_fields.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for proper disposal
            using (var doc = new Document(inputPath))
            {
                // Enumerate all form fields and output their names and values
                foreach (Field field in doc.Form?.Fields ?? Array.Empty<Field>())
                {
                    string name = field.FullName ?? field.Name ?? "<unnamed>";
                    string value = field.Value?.ToString() ?? string.Empty;
                    Console.WriteLine($"Field Name: {name}, Value: {value}");
                }

                // Export all form field data (widget annotations) to an XFDF file using the core API
                using (var xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
                {
                    doc.ExportAnnotationsToXfdf(xfdfStream);
                }

                Console.WriteLine($"Form data exported to '{xfdfPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
