// Add List Item to PDF List Box
//
// Shows how to bind a PDF with FormEditor, add a new item (Germany) to an existing list box field,
// and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "output085.pdf";
        const string listBoxName = "CountryList";
        const string newItem = "Germany";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the source PDF and add a new item to the existing list box.
        using (var editor = new FormEditor())
        {
            editor.BindPdf(inputPath);
            // Add the new list item – FormEditor provides AddListItem for ListBox/ComboBox fields.
            editor.AddListItem(listBoxName, newItem);
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
