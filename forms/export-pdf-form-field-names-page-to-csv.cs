// Export PDF Form Field Names from a Specific Page to CSV
//
// Loads a PDF, selects form fields that belong to page 22, and writes their names to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputCsv = "forms_page22.csv";
        const int targetPage = 22;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that the document contains form fields
                var form = doc.Form;
                if (form == null || form.Fields == null || form.Fields.Count() == 0)
                {
                    Console.WriteLine("No form fields found in the document.");
                    return;
                }

                // Open the CSV file for writing
                using (StreamWriter writer = new StreamWriter(outputCsv, false))
                {
                    // Write CSV header
                    writer.WriteLine("FieldName");

                    // Enumerate all form fields and select those that belong to the target page
                    foreach (Field field in form.Fields)
                    {
                        // Field.PageIndex is zero‑based; add 1 to compare with the 1‑based page number
                        if (field.PageIndex + 1 == targetPage)
                        {
                            // Escape double quotes in the field name, then write as a quoted CSV value
                            string name = field.Name?.Replace("\"", "\"\"") ?? string.Empty;
                            writer.WriteLine($"\"{name}\"");
                        }
                    }
                }

                Console.WriteLine($"Exported form field names from page {targetPage} to {outputCsv}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
