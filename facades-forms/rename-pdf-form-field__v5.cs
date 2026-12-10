// Rename PDF Form Field with FormEditor
//
// Demonstrates how to load a PDF, bind it to a FormEditor, rename an existing form field, and save
// the updated document using Aspose.Pdf.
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
        const string outputPath = "renamed2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            FormEditor formEditor = new FormEditor();
            formEditor.BindPdf(inputPath);
            formEditor.RenameField("LastName", "FamilyName");
            formEditor.Save(outputPath);
            Console.WriteLine($"Field renamed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}