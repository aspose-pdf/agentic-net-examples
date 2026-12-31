// Set Form Field Border Color Using FormEditor Facade
//
// Shows how to bind a PDF to FormEditor, configure the FormFieldFacade border color to blue, apply
// the appearance to a specific field, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // System.Drawing.Color is required for FormEditor.Facade
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output31.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable – use a using block
        using (FormEditor editor = new FormEditor())
        {
            // Bind the PDF document to the editor
            editor.BindPdf(inputPath);

            // Configure the appearance on the editor's Facade (uses System.Drawing.Color)
            editor.Facade.BorderColor = System.Drawing.Color.Blue;
            // You can set other appearance properties here if needed, e.g.:
            // editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin;
            // editor.Facade.BorderStyle = FormFieldFacade.BorderStyleSolid;

            // Apply the configured appearance to the specific field
            editor.DecorateField("ZipCode");

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Decorated PDF saved to '{outputPath}'.");
    }
}
