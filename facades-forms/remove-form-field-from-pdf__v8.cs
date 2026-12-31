// Remove a Form Field from a PDF using FormEditor
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.FormEditor, delete a specific form field,
// and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "removed3.pdf";
        const string fieldName = "Email";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (FormEditor editor = new FormEditor())
            {
                // Load the PDF into the FormEditor
                editor.BindPdf(inputPath);

                // Remove the specified form field (FormEditor uses RemoveField, not DeleteField)
                editor.RemoveField(fieldName);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Field '{fieldName}' removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
