// Delete List Item from PDF Form Field
//
// Shows how to bind a PDF using FormEditor, remove a specific list item (e.g., "Mexico") from a
// list box field, and save the modified document.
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
        const string outputPath = "output13.pdf";
        const string fieldName  = "CountryList";
        const string itemToDelete = "Mexico";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor does NOT implement IDisposable, so we instantiate it directly.
            FormEditor formEditor = new FormEditor();

            // Bind the PDF document to the editor.
            formEditor.BindPdf(inputPath);

            // Delete the specified list item from the list field.
            // The correct method name is DelListItem (not DeleteListItem).
            formEditor.DelListItem(fieldName, itemToDelete);

            // Save the modified PDF.
            formEditor.Save(outputPath);

            Console.WriteLine($"List item \"{itemToDelete}\" removed from field \"{fieldName}\". Saved to \"{outputPath}\".");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
