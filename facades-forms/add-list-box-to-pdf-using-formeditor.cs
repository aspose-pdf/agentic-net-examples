// Add List Box to PDF Using FormEditor
//
// Shows how to bind an existing PDF, define a list box with items, place it on page 1, and save the
// modified document using Aspose.Pdf FormEditor.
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
        const string inputPath = "source.pdf";
        const string outputPath = "output079.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create a FormEditor instance and bind the existing PDF.
            FormEditor editor = new FormEditor();
            editor.BindPdf(inputPath);

            // Define list box items.
            string[] countries = new[] { "USA", "Canada", "Mexico" };

            // For ListBox (and ComboBox) the Items property must be set before adding the field.
            editor.Items = countries;

            // Add a ListBox field named "CountryList" on page 1.
            // Coordinates are lower‑left (100,100) and upper‑right (200,120).
            editor.AddField(FieldType.ListBox, "CountryList", 1, 100, 100, 200, 120);

            // Save the modified PDF.
            editor.Save(outputPath);
            editor.Close();

            Console.WriteLine($"List box added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
