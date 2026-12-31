// Set Maximum Character Limit for PDF Form Field
//
// Shows how to bind an existing PDF, apply a character length restriction to a text form field, and
// save the modified document using Aspose.Pdf's FormEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "schedule_form_v3.pdf";
        const string outputPath = "location_limited.pdf";
        const string fieldName = "Location";
        const int maxLength = 12;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor does not implement IDisposable; instantiate directly.
            FormEditor editor = new FormEditor();

            // Bind the existing PDF document.
            editor.BindPdf(inputPath);

            // Set the maximum character limit for the specified text field.
            // FormEditor provides SetFieldLimit(name, limit) for this purpose.
            editor.SetFieldLimit(fieldName, maxLength);

            // Save the modified PDF.
            editor.Save(outputPath);

            // Optionally close the editor (releases internal resources).
            editor.Close();

            Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
