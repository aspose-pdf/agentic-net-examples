// Set Form Field Character Limit in PDF
//
// Demonstrates how to load a PDF, set a maximum character length for a specific form field using
// Aspose.Pdf.Facades.FormEditor, and save the updated document.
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
        const string outputPath = "output.pdf";
        const string fieldName  = "securityAnswer";
        const int    maxLength  = 30;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we instantiate it directly.
        FormEditor formEditor = new FormEditor();

        // Load the PDF into the editor.
        formEditor.BindPdf(inputPath);

        // Set the character limit for the specified form field.
        formEditor.SetFieldLimit(fieldName, maxLength);

        // Save the updated PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"Field '{fieldName}' limit set to {maxLength} characters. Saved to '{outputPath}'.");
    }
}