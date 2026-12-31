// Rename PDF Form Field Using FormEditor
//
// Demonstrates how to load a PDF, bind it to a FormEditor, rename a form field, and save the
// updated document using Aspose.Pdf.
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
        const string outputPath = "renamed2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we manage its lifecycle manually
        FormEditor formEditor = new FormEditor();

        // Load the PDF document
        formEditor.BindPdf(inputPath);

        // Rename the form field
        formEditor.RenameField("LastName", "FamilyName");

        // Save the updated PDF
        formEditor.Save(outputPath);

        // Release resources
        formEditor.Close();

        Console.WriteLine($"Field renamed and saved to '{outputPath}'.");
    }
}