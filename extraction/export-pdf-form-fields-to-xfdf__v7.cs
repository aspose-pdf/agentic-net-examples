// Export PDF Form Fields to XFDF
//
// Loads a PDF document, enumerates all form field names and values, and exports the complete form
// data to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormE.pdf";
        const string outputPath = "FormE_fields.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Enumerate all form fields and output their names and values
            var form = doc.Form;
            if (form?.Fields != null && form.Fields.Any())
            {
                foreach (var field in form.Fields)
                {
                    string name = field.Name ?? field.FullName;
                    string value = field.Value?.ToString() ?? string.Empty;
                    Console.WriteLine($"Field Name: {name}, Value: {value}");
                }
            }
            else
            {
                Console.WriteLine("No form fields found in the document.");
            }

            // Export the complete form data to an XFDF file using the core API
            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                doc.ExportAnnotationsToXfdf(fs);
            }
        }

        Console.WriteLine($"Form fields exported to '{outputPath}'.");
    }
}
