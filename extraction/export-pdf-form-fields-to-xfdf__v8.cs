// Export PDF Form Fields to XFDF
//
// Loads a PDF document, enumerates all form fields displaying their names and values, and exports
// the form data to an XFDF file.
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
        const string inputPath = "FormF.pdf";
        const string outputPath = "FormF_fields.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Enumerate all form fields and display their names and values
            foreach (Field field in doc.Form.Fields)
            {
                Console.WriteLine($"Field Name: {field.FullName}, Value: {field.Value}");
            }

            // Export the form (widget) annotations, which include the form field data, to an XFDF file
            doc.ExportAnnotationsToXfdf(outputPath);
        }

        Console.WriteLine($"XFDF file saved to '{outputPath}'.");
    }
}
