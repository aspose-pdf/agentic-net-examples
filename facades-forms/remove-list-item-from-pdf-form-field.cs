// Remove List Item from PDF Form Field
//
// Demonstrates how to bind an existing PDF with FormEditor, delete a specific option (e.g.,
// "Finance") from a list/combobox form field, and save the updated document.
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
        const string outputPath = "output29.pdf";
        const string fieldName = "DepartmentList";
        const string itemToRemove = "Finance";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (var editor = new FormEditor())
            {
                // Bind the existing PDF. No Document instance is required.
                editor.BindPdf(inputPath);

                // Remove the specified option from the list/combobox field.
                // DelListItem does nothing if the option is not present, so no extra check is needed.
                editor.DelListItem(fieldName, itemToRemove);
                Console.WriteLine($"Attempted to remove item '{itemToRemove}' from field '{fieldName}'.");

                // Save the modified PDF.
                editor.Save(outputPath);
                Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
