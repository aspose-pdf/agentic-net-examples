// Add List Item to PDF Form ListBox
//
// Demonstrates loading a PDF form, binding it with FormEditor, adding a new item to a ListBox
// field, and saving the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "schedule_form_v4.pdf";
        const string outputPath = "shift_morning.pdf";
        const string listBoxName = "Shift";
        const string newItem    = "Morning";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the existing PDF form.
            formEditor.BindPdf(inputPath);

            // Add the new list item to the specified ListBox field.
            formEditor.AddListItem(listBoxName, newItem);

            // Save the modified PDF to a new file.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"List item added and saved to '{outputPath}'.");
    }
}