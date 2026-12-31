// Rename PDF Form Field using FormEditor
//
// Demonstrates how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, rename an existing form
// field, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";
        const string outputPath = "relabeled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so a plain instance is sufficient
        FormEditor formEditor = new FormEditor();

        // Load the PDF into the editor
        formEditor.BindPdf(inputPath);

        // Rename the form field from OldLabel to NewLabel
        formEditor.RenameField("OldLabel", "NewLabel");

        // Save the updated PDF
        formEditor.Save(outputPath);

        Console.WriteLine($"Renamed field saved to '{outputPath}'.");
    }
}