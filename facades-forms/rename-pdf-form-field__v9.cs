// Rename PDF Form Field Using FormEditor
//
// Demonstrates how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, rename a specific form
// field, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "relabeled.pdf";
        const string oldFieldName = "OldLabel";
        const string newFieldName = "NewLabel";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor does not implement IDisposable, so no using block is needed.
            FormEditor formEditor = new FormEditor();

            // Load the PDF into the editor.
            formEditor.BindPdf(inputPath);

            // Rename the specified form field.
            formEditor.RenameField(oldFieldName, newFieldName);

            // Save the updated PDF.
            formEditor.Save(outputPath);

            Console.WriteLine($"Field '{oldFieldName}' renamed to '{newFieldName}' and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}