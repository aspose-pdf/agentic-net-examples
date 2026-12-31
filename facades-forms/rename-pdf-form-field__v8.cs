// Rename PDF Form Field Using FormEditor
//
// Demonstrates how to load a PDF, bind it to a FormEditor, rename a specific form field, and save
// the updated document.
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
        const string outputPath = "renamed5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so a plain instance is sufficient.
        FormEditor formEditor = new FormEditor();

        // Load the PDF into the editor.
        formEditor.BindPdf(inputPath);

        // Rename the form field from 'Address' to 'StreetAddress'.
        formEditor.RenameField("Address", "StreetAddress");

        // Save the updated PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"Field renamed and saved to '{outputPath}'.");
    }
}