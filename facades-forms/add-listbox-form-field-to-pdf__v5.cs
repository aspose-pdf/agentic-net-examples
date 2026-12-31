// Add ListBox Field to PDF Form
//
// Shows how to load an existing PDF with FormEditor, insert a ListBox form field on page two, and
// save the modified document.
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
        const string inputPath = "application_form.pdf";
        const string outputPath = "departments.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF with FormEditor.
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Rectangle where the ListBox will be placed on page 2.
            // Coordinates are in points: lower‑left X, lower‑left Y, upper‑right X, upper‑right Y.
            float llx = 100f, lly = 500f, urx = 250f, ury = 550f;

            // Items to display in the ListBox.
            string[] departments = { "HR", "Finance", "IT", "Marketing", "Sales" };

            // For ListBox (and ComboBox) the Items collection must be set before adding the field.
            editor.Items = departments;

            // Add a ListBox field named "Departments" on page 2.
            editor.AddField(FieldType.ListBox, "Departments", 2, llx, lly, urx, ury);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"ListBox field added and saved to '{outputPath}'.");
    }
}
