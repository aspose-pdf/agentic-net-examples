// Remove ListBox Item from PDF Form
//
// Shows how to bind a PDF with FormEditor, delete a specific item from a ListBox form field, and
// save the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "contract.pdf";
        const string outputPath = "cleaned.pdf";
        const string listBoxFieldName = "ListBox1";
        const string itemToRemove = "Obsolete";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor is used for editing form fields. It implements IDisposable, so we wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Delete the specified item from the ListBox. DelListItem does nothing if the item does not exist,
            // so no extra existence check is required.
            editor.DelListItem(listBoxFieldName, itemToRemove);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
