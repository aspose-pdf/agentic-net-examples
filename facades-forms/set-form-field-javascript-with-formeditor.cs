// Set Form Field JavaScript with FormEditor
//
// Shows how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, assign a JavaScript script to
// a form field, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output10.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable; use using for deterministic disposal
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the PDF document to the editor
            formEditor.BindPdf(inputPath);

            // Set JavaScript for the form field named "CustomerName"
            formEditor.SetFieldScript("CustomerName", "event.value='John';");

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Saved output PDF to '{outputPath}'.");
    }
}