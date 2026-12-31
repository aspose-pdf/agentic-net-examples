// Add List Item to PDF Form ListBox
//
// Shows how to bind a PDF form with FormEditor, add a new entry to a ListBox field, and save the
// modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "schedule_form_v2.pdf";
        const string outputPath = "shift_night.pdf";
        const string fieldName  = "Shift";
        const string newItem    = "Night";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we instantiate it normally
        FormEditor formEditor = new FormEditor();

        try
        {
            // Bind the PDF document to the FormEditor
            formEditor.BindPdf(inputPath);

            // Add the new list item to the specified ListBox field
            formEditor.AddListItem(fieldName, newItem);

            // Save the modified PDF to the output path
            formEditor.Save(outputPath);
        }
        finally
        {
            // Release any resources held by FormEditor
            formEditor.Dispose(); // FormEditor implements IDisposable in newer versions; safe to call
        }

        Console.WriteLine($"List item \"{newItem}\" added to field \"{fieldName}\" and saved as \"{outputPath}\".");
    }
}