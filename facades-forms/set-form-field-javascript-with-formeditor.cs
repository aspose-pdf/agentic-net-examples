// Set JavaScript for PDF Form Field using FormEditor
//
// Demonstrates how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, assign a JavaScript
// script to a form field, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output10.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we manage it manually.
        FormEditor formEditor = new FormEditor();

        // Bind the PDF document to the editor.
        formEditor.BindPdf(inputPath);

        // Set JavaScript for the form field named "CustomerName".
        formEditor.SetFieldScript("CustomerName", "event.value='John';");

        // Save the updated PDF.
        formEditor.Save(outputPath);

        // Release resources.
        formEditor.Close();

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}