// Apply Green Border to ListBox Fields
//
// Demonstrates how to bind a PDF with FormEditor, configure a FormFieldFacade to use a green
// border, and decorate all ListBox form fields before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for Color
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output18.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use FormEditor inside a using block to ensure resources are released
        using (FormEditor editor = new FormEditor())
        {
            // Bind the PDF document to the editor
            editor.BindPdf(inputPath);

            // Configure the appearance that will be applied to ListBox fields
            editor.Facade.BorderColor = Color.Green;                     // System.Drawing.Color
            editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin; // optional, thin border
            editor.Facade.BorderStyle = FormFieldFacade.BorderStyleSolid; // optional, solid line

            // Apply the configured facade to every ListBox field in the document
            editor.DecorateField(FieldType.ListBox);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved decorated PDF to '{outputPath}'.");
    }
}
