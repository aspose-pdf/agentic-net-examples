// Remove Temporary Form Fields from PDF
//
// Demonstrates how to delete form fields whose names start with "Temp_" from a PDF using
// Aspose.Pdf.Facades. The example loads the document, identifies temporary fields, removes them,
// and saves the cleaned PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Retrieve all form field names via the Form facade (not FormEditor)
        string[] fieldNames;
        using (var form = new Form())
        {
            form.BindPdf(inputPath);
            fieldNames = form.FieldNames; // FieldNames is a string[]
        }

        // Delete fields whose names start with "Temp_" using FormEditor
        using (var editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            foreach (var name in fieldNames.Where(n => n.StartsWith("Temp_", StringComparison.Ordinal)))
            {
                editor.RemoveField(name); // real member for deletion
            }

            editor.Save(outputPath);
        }

        Console.WriteLine($"Temporary fields removed. Output saved to '{outputPath}'.");
    }
}
