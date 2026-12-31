// Export PDF Form Fields to JSON using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing form fields and export all field values to a JSON file
// using the Form facade's ExportJson method.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "JsonInput.pdf";
        const string outputJson = "FieldsOutput.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Form implements IDisposable, so wrap it in a using block for deterministic cleanup.
        using (Form form = new Form())
        {
            // Bind the PDF document that contains form fields.
            form.BindPdf(inputPdf);

            // Export all form field values to a JSON file using the Stream overload.
            using (FileStream jsonStream = new FileStream(outputJson, FileMode.Create, FileAccess.Write))
            {
                // The second argument controls indentation (true = indented output).
                form.ExportJson(jsonStream, true);
            }

            // Explicit close is optional because the using statement will dispose the object.
            form.Close();
        }

        Console.WriteLine($"Form fields exported to '{outputJson}'.");
    }
}
