// Generate Report of PDF Form Fields on Page 12
//
// Loads a PDF, enumerates all form fields, extracts those located on page 12, writes their names
// and types to a text report, and saves the unchanged PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string reportPath = "forms_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
            {
                // Prepare the report file
                using (StreamWriter writer = new StreamWriter(reportPath, false))
                {
                    // Iterate over all form fields in the document
                    foreach (Aspose.Pdf.Forms.Field field in doc.Form.Fields)
                    {
                        // Determine the page number of the field.
                        // Not all field types expose PageNumber directly, so use reflection.
                        int pageNumber = -1;
                        var prop = field.GetType().GetProperty("PageNumber");
                        if (prop != null && prop.PropertyType == typeof(int))
                        {
                            pageNumber = (int)prop.GetValue(field);
                        }

                        // Process only fields that belong to page 12
                        if (pageNumber == 12)
                        {
                            string name = field.PartialName ?? field.Name ?? "Unnamed";
                            string typeName = field.GetType().Name;
                            writer.WriteLine($"{name}: {typeName}");
                        }
                    }
                }

                // Save the (unchanged) PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Form report written to '{reportPath}'. PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}