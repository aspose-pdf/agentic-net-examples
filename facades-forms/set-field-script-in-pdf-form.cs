// Add JavaScript to a PDF Form Field
//
// Demonstrates how to load a PDF, bind it with FormEditor, assign a JavaScript action to a specific
// form field, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output27.pdf";
        const string fieldName  = "EmailAddress";
        const string script     = "event.value='example@domain.com';";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor does not implement IDisposable, so no using block.
            FormEditor formEditor = new FormEditor();

            // Load the PDF document.
            formEditor.BindPdf(inputPath);

            // Set JavaScript for the specified form field.
            formEditor.SetFieldScript(fieldName, script);

            // Save the modified PDF.
            formEditor.Save(outputPath);

            Console.WriteLine($"Saved output to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}