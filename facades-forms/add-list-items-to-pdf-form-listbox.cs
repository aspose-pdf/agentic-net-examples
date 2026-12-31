// Add List Items to PDF ListBox with FormEditor
//
// Demonstrates how to bind a PDF to a FormEditor, add multiple items to an existing ListBox field,
// and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "schedule.pdf";
        const string outputPath = "shifts.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF to a FormEditor instance and add list items to the existing ListBox field "Shift"
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // FormEditor provides AddListItem(name, value) for ListBox/ComboBox fields.
            editor.AddListItem("Shift", "Morning");
            editor.AddListItem("Shift", "Afternoon");

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
