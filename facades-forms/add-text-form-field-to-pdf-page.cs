// Add Text Form Field to PDF Using FormEditor
//
// Shows how to load an existing PDF, bind it to the FormEditor facade, add a single‑line text field
// on a specific page, and save the modified document.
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
        const string outputPath = "output19.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor is a facade for form manipulation and implements IDisposable.
        using (FormEditor editor = new FormEditor())
        {
            // Bind the existing PDF document.
            editor.BindPdf(inputPath);

            // Add a single‑line text field named "AddressLine" on page 4.
            // Coordinates are lower‑left (200,250) and upper‑right (350,300).
            // Use AddField with FieldType.Text – there is no AddTextField method.
            editor.AddField(FieldType.Text, "AddressLine", 4, 200, 250, 350, 300);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Form field added and saved to '{outputPath}'.");
    }
}
