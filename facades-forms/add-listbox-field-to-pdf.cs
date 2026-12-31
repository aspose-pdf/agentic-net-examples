// Add ListBox Form Field to PDF using FormEditor
//
// Demonstrates how to bind an existing PDF with FormEditor, set list items, add a ListBox field on
// a specific page, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "contract_draft.pdf";
        const string outputPath = "terms_box.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize FormEditor and bind the existing PDF document
            using (FormEditor editor = new FormEditor())
            {
                editor.BindPdf(inputPath);

                // Items to display in the ListBox (must be set before adding the field)
                string[] listItems = { "Term 1", "Term 2", "Term 3" };
                editor.Items = listItems;

                // Add a ListBox field named "Terms" on page 3.
                // Parameters: field type, name, page (1‑based), llx, lly, urx, ury
                editor.AddField(FieldType.ListBox, "Terms", 3, 100, 500, 300, 600);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"ListBox added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
