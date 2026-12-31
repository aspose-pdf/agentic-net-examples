// Delete List Item from PDF ListBox using FormEditor
//
// Shows how to open a PDF, remove a specific item from a ListBox form field with FormEditor, and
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
        const string inputPath = "draft_form_v4.pdf";
        const string outputPath = "cleaned_templist.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable; use a using block for deterministic cleanup.
        using (var editor = new FormEditor())
        {
            try
            {
                // Load the PDF document.
                editor.BindPdf(inputPath);

                // Remove the list item "Temp" from the ListBox field named "TempList".
                // The correct method name is DelListItem (not DeleteListBoxItem).
                editor.DelListItem("TempList", "Temp");

                // Save the modified PDF.
                editor.Save(outputPath);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
