// Export PDF Form Fields to FDF
//
// Loads a PDF document, enumerates its form fields to display their names and values, and saves the
// collected form data to an FDF file.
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
        const string inputPath = "FormG.pdf";
        const string outputFdf = "FormG_fields.fdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for proper disposal
            using (Document doc = new Document(inputPath))
            {
                // Enumerate all form fields via the Form.Fields collection
                foreach (Field field in doc.Form.Fields)
                {
                    // PartialName gives the field's name; Value holds its current content
                    string name = field.PartialName ?? "<unnamed>";
                    string value = field.Value?.ToString() ?? "<null>";
                    Console.WriteLine($"Field Name: {name}, Value: {value}");
                }

                // Export the form data to an FDF file.
                // Use the overload that infers the format from the file extension.
                doc.Save(outputFdf);
                Console.WriteLine($"Form data exported to {outputFdf}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
