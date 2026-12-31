// Add List Item to PDF Form ListBox
//
// Demonstrates loading a PDF, binding a FormEditor, adding a new option to a ListBox form field,
// and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "feedback.pdf";
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a FormEditor, bind the source PDF and add the new list item.
        FormEditor editor = new FormEditor();
        editor.BindPdf(inputPath);

        // Add the "Excellent" option to the ListBox field named "Rating".
        // FormEditor works with the facade API – use AddListItem instead of trying to
        // retrieve a ListBoxField object.
        editor.AddListItem("Rating", "Excellent");

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
