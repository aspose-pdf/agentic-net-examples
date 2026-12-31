// Add List Item to PDF Form ListBox
//
// Shows how to open an existing PDF form, add a new entry to a ListBox field using the FormEditor
// facade, and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "survey_form_v2.pdf";
        const string outputPath = "updated_feedback.pdf";
        const string listBoxName = "Feedback";
        const string newItem = "Very Satisfied";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor is a facade class; it does NOT implement IDisposable.
            var formEditor = new FormEditor();

            // Load the existing PDF.
            formEditor.BindPdf(inputPath);

            // Add a new list item to the specified ListBox field.
            // The correct method name is AddListItem (not AddListBoxItem).
            formEditor.AddListItem(listBoxName, newItem);

            // Save the modified PDF.
            formEditor.Save(outputPath);
            formEditor.Close();

            Console.WriteLine($"List item added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
