// Delete List Item from PDF ListBox using FormEditor
//
// Shows how to load a PDF, remove a specific list item from a ListBox form field, and save the
// updated document using Aspose.Pdf.Facades.FormEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "contract_form_v2.pdf";
        const string outputPath = "cleaned_options.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable in older versions, so we use a plain instance.
        FormEditor editor = new FormEditor();
        try
        {
            // Load the PDF document.
            editor.BindPdf(inputPath);

            // Delete the list item "Deprecated" from the ListBox named "Options".
            // The correct method name is DelListItem (not DeleteListItem).
            editor.DelListItem("Options", "Deprecated");

            // Save the modified PDF.
            editor.Save(outputPath);
        }
        finally
        {
            // Ensure resources are released.
            editor.Close();
        }

        Console.WriteLine($"Saved cleaned PDF to '{outputPath}'.");
    }
}
