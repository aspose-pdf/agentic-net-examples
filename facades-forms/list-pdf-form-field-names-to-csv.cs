// List PDF Form Field Names and Export to CSV
//
// Demonstrates how to bind a PDF to the Aspose.Pdf.Facades.Form facade, retrieve all form field
// names, and write them to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputCsv = "fieldslist.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF document and bind it to the Form facade
            using (Document doc = new Document(inputPdf))
            using (Form form = new Form(doc))
            {
                // Retrieve all form field names via the Form facade
                var fieldNames = form.FieldNames; // IEnumerable<string>

                // Write the field names to a CSV file
                using (StreamWriter writer = new StreamWriter(outputCsv))
                {
                    foreach (var name in fieldNames)
                    {
                        writer.WriteLine(name);
                    }
                }
            }

            Console.WriteLine($"Field names saved to '{outputCsv}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
