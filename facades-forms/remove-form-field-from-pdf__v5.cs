// Remove a Form Field from a PDF using FormEditor
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.FormEditor, remove a specific form field,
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
        const string inputPath = "input.pdf";
        const string outputPath = "output21.pdf";
        const string fieldName = "PhoneNumber";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor implements IDisposable, so wrap it in a using block
            using (FormEditor formEditor = new FormEditor())
            {
                // Bind the PDF document to the FormEditor
                formEditor.BindPdf(inputPath);

                // Remove the form field named "PhoneNumber"
                formEditor.RemoveField(fieldName);

                // Save the modified PDF
                formEditor.Save(outputPath);
            }

            Console.WriteLine($"Field '{fieldName}' removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
