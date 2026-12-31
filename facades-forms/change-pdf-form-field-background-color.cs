// Change Background Color of a PDF Form Field Using FormEditor
//
// Demonstrates loading a PDF, binding it to FormEditor, applying a FormFieldFacade to set the
// background and border of the "Summary" field, and saving the modified document.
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
        const string outputPath = "SummaryBg.pdf";
        const string fieldName = "Summary";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so use a using block
        using (FormEditor editor = new FormEditor())
        {
            // Bind the source PDF
            editor.BindPdf(inputPath);

            // Configure the facade – this defines the appearance that will be applied
            editor.Facade = new FormFieldFacade
            {
                BackgroundColor = System.Drawing.Color.LightGray,
                BorderColor = System.Drawing.Color.DarkGray,
                BorderWidth = FormFieldFacade.BorderWidthThin, // 1.0f equivalent
                BorderStyle = FormFieldFacade.BorderStyleSolid
            };

            // Apply the facade to the specific field
            editor.DecorateField(fieldName);

            // Save the modified document
            editor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
