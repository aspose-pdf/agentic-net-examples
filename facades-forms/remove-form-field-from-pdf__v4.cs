// Remove a Form Field from a PDF using FormEditor
//
// Demonstrates how to load a PDF, bind it to a FormEditor, delete a specific form field, and save
// the modified document.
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
        const string outputPath = "output3.pdf";
        const string fieldName = "CustomerName";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF document into the editor.
            formEditor.BindPdf(inputPath);

            // Remove the form field named "CustomerName" if it exists.
            formEditor.RemoveField(fieldName);

            // Save the modified PDF to the specified output file.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' removed and saved to '{outputPath}'.");
    }
}
