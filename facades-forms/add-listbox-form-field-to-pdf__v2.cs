// Add ListBox Form Field to PDF using FormEditor
//
// Demonstrates how to bind an existing PDF with the FormEditor facade, set list items, add a
// ListBox field on a specific page, and save the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output20.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a FormEditor facade and bind the existing PDF
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Items for the ListBox field
            string[] items = new[] { "HR", "Finance", "IT", "Marketing" };

            // Set the items before adding a ListBox (or ComboBox) field
            editor.Items = items;

            // Add a ListBox field named "DepartmentList" on page 1 (1‑based index)
            // Parameters: field type, name, page number, llx, lly, urx, ury
            editor.AddField(FieldType.ListBox, "DepartmentList", 1, 50, 400, 150, 450);

            // Save the modified PDF
            editor.Save(outputPath);
        }
    }
}
