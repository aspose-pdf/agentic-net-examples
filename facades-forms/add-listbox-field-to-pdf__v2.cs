// Add ListBox Field to PDF Form
//
// Shows how to use Aspose.Pdf.Facades.FormEditor to insert a ListBox form field on a specific page
// of an existing PDF and save the modified document.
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
        const string inputPath = "draft_form_v6.pdf";
        const string outputPath = "categories_box.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Items to display in the ListBox
        string[] categories = new[] { "Category A", "Category B", "Category C" };

        // Position of the ListBox on page 3 (coordinates in points)
        Rectangle rect = new Rectangle(100, 500, 250, 550);

        // FormEditor works with PDF files directly
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Items must be assigned before adding a ListBox/ComboBox/Radio field
            editor.Items = categories;

            // Add a ListBox field named "Categories" on page 3
            editor.AddField(FieldType.ListBox, "Categories", 3,
                (float)rect.LLX, (float)rect.LLY, (float)rect.URX, (float)rect.URY);

            editor.Save(outputPath);
        }

        Console.WriteLine($"ListBox field added and saved to '{outputPath}'.");
    }
}
