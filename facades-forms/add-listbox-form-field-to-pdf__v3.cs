// Add ListBox Form Field to PDF
//
// Shows how to open an existing PDF, insert a ListBox form field on a specific page, populate it
// with items, and save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "listbox_added.pdf";

        // Verify the source file exists
        if (!System.IO.File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable – use a using block
        using (FormEditor editor = new FormEditor())
        {
            // Bind the existing PDF document
            editor.BindPdf(inputPath);

            // Rectangle for the ListBox (llx, lly, urx, ury) – use float values as required by the API
            float llx = 100f;
            float lly = 500f;
            float urx = 200f;
            float ury = 550f;

            // Add a ListBox field on page 2
            editor.AddField(FieldType.ListBox, "MyListBox", 2, llx, lly, urx, ury);

            // Populate the ListBox items
            string[] items = { "Option 1", "Option 2", "Option 3" };
            foreach (var item in items)
            {
                editor.AddListItem("MyListBox", item);
            }

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"ListBox added and saved to '{outputPath}'.");
    }
}
