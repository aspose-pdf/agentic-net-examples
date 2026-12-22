// Export PDF Form Fields to XFDF
//
// Loads a PDF document, enumerates its form fields, and exports the form data as an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "FormH.pdf";
        const string xfdfPath = "FormH_fields.xfdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // List all form fields
                if (doc.Form != null && doc.Form.Fields != null)
                {
                    Console.WriteLine("Form fields:");
                    foreach (var field in doc.Form.Fields)
                    {
                        Console.WriteLine($"- {field.FullName}");
                    }
                }

                // Export form field data (as annotations) to XFDF
                using (FileStream fs = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
                {
                    doc.ExportAnnotationsToXfdf(fs);
                }

                Console.WriteLine($"Field data exported to '{xfdfPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
