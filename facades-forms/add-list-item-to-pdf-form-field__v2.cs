// Add List Item to PDF Form Field
//
// Demonstrates loading a PDF, binding a FormEditor, adding a new item to a list box form field, and
// saving the updated document.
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
        const string outputPath = "output28.pdf";
        const string fieldName = "DepartmentList";
        const string newItem = "HR";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so use a using block for deterministic disposal
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF document
            formEditor.BindPdf(inputPath);

            // Add a new item "HR" to the list field named DepartmentList
            formEditor.AddListItem(fieldName, newItem);

            // Save the updated PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}