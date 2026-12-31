// Remove List Item from PDF ListBox using FormEditor
//
// Shows how to bind a PDF with FormEditor, delete a specific item from a ListBox field, and save
// the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "invoice_form_v4.pdf";
        const string outputPath = "cleaned_options2.pdf";
        const string listBoxName = "Options";
        const string itemToRemove = "Discount";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the FormEditor facade
            var formEditor = new FormEditor();
            formEditor.BindPdf(inputPath);

            // Remove the specified list item from the ListBox field
            // FormEditor provides DelListItem(fieldName, itemValue) for this purpose.
            formEditor.DelListItem(listBoxName, itemToRemove);

            // Save the updated PDF
            formEditor.Save(outputPath);
            Console.WriteLine($"Item '{itemToRemove}' removed (if it existed). Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
