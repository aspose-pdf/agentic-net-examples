// Add List Item to PDF Form Field using FormEditor
//
// Demonstrates how to load a PDF, bind it with Aspose.Pdf.Facades.FormEditor, add a new item to a
// list box form field, and save the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output11.pdf";
        const string fieldName  = "CountryList";
        const string newItem    = "USA";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we instantiate it directly.
        FormEditor formEditor = new FormEditor();

        // Load the PDF into the editor.
        formEditor.BindPdf(inputPath);

        // Add the new list item to the specified list field.
        formEditor.AddListItem(fieldName, newItem);

        // Save the modified PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"List item '{newItem}' added to field '{fieldName}' and saved as '{outputPath}'.");
    }
}