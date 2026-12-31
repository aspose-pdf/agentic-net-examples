// Set Form Field Border Color Using FormEditor Facade
//
// Demonstrates how to load a PDF, bind it to a FormEditor, set the border color of a form field via
// the Facade, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output15.pdf";
        const string fieldName = "EmailAddress";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we instantiate it directly.
        FormEditor editor = new FormEditor();

        // Bind the PDF file to the FormEditor.
        editor.BindPdf(inputPath);

        // Configure the appearance on the editor's Facade.
        editor.Facade.BorderColor = System.Drawing.Color.Red; // fully qualified to avoid ambiguity
        // Optional additional decoration (uncomment if needed):
        // editor.Facade.BackgroundColor = System.Drawing.Color.LightGray;
        // editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin; // float constant
        // editor.Facade.BorderStyle = FormFieldFacade.BorderStyleSolid; // int constant

        // Apply the decoration to the specific field.
        editor.DecorateField(fieldName);

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Form field '{fieldName}' updated and saved to '{outputPath}'.");
    }
}
