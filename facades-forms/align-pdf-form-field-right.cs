// Right‑Align a PDF Form Field Using FormFieldFacade
//
// Shows how to bind a PDF with FormEditor, set a FormFieldFacade alignment to right, apply the
// facade to a specific form field, and save the updated document.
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
        const string outputPath = "output32.pdf";
        const string fieldName = "Comments";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to a FormEditor instance
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Configure the facade – set alignment to Right
            editor.Facade = new FormFieldFacade
            {
                Alignment = FormFieldFacade.AlignRight // right‑aligned text
            };

            // Apply the facade decoration to the specific field
            editor.DecorateField(fieldName);

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
