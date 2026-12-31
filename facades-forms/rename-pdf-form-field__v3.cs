// Rename PDF Form Field Using FormEditor
//
// Demonstrates how to load a PDF, bind it to a FormEditor, rename an existing form field, and save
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output6.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor handles PDF form operations.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF into the editor.
            formEditor.BindPdf(inputPath);

            // Rename the form field from CustomerName to ClientName.
            formEditor.RenameField("CustomerName", "ClientName");

            // Save the updated PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Renamed field saved to '{outputPath}'.");
    }
}