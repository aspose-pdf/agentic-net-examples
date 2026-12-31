// Remove ListBox Field from PDF using FormEditor
//
// Shows how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, remove a ListBox field named
// "CountryList", and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output4.pdf";
        const string fieldName = "CountryList";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so we use a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Bind the PDF document to the editor.
            editor.BindPdf(inputPath);

            // Remove the ListBox field named "CountryList".
            // The correct method name is RemoveField, not DeleteField.
            editor.RemoveField(fieldName);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Field \"{fieldName}\" removed. Output saved to \"{outputPath}\".");
    }
}
