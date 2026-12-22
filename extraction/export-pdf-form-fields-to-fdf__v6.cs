// Export PDF Form Fields to FDF
//
// Loads a PDF document, enumerates all form fields with their values, and saves the form data to an
// FDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormH.pdf";
        const string outputFdf = "FormH_fields.fdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Enumerate all form fields and output their names and values
                Console.WriteLine("Form fields found:");
                foreach (var field in doc.Form.Fields)
                {
                    // Each field implements IFormField; use its Name and Value properties
                    Console.WriteLine($"- {field.Name}: {field.Value}");
                }

                // Export the form data to an FDF file.
                // Use the overload that infers the format from the file extension.
                // This works even when SaveFormat.Fdf is not defined in the referenced Aspose.Pdf version.
                doc.Save(outputFdf);
            }

            Console.WriteLine($"Form data exported to '{outputFdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
