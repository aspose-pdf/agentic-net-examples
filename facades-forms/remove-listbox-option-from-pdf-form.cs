// Delete ListBox Item from PDF Form
//
// Shows how to load a PDF, bind a FormEditor, remove a specific item from a ListBox field, and save
// the cleaned PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "contract_template.pdf";
        const string outputPath = "cleaned_template.pdf";
        const string listBoxName = "Options";
        const string itemToDelete = "OldOption";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor implements IDisposable, so we use a using block.
            using (var editor = new FormEditor())
            {
                // Bind the source PDF.
                editor.BindPdf(inputPath);

                // Remove the specified item from the ListBox field.
                // The correct method name is DelListItem (not DeleteListBoxItem).
                editor.DelListItem(listBoxName, itemToDelete);

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
