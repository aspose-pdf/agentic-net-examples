// Set Maximum Character Limit on PDF Form Field
//
// Shows how to open a PDF form, apply a 50‑character limit to a specific text field using
// FormEditor, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "survey.pdf";
        const string outputPath = "limited.pdf";
        const string fieldName  = "comment"; // name of the form field to limit

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor implements IDisposable – using ensures resources are released.
            using (FormEditor editor = new FormEditor())
            {
                // Load the PDF.
                editor.BindPdf(inputPath);

                // Set maximum character limit of 50 for the specified field.
                // The correct API member is SetFieldLimit(string fieldName, int maxLength).
                editor.SetFieldLimit(fieldName, 50);

                // Save the updated PDF.
                editor.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
