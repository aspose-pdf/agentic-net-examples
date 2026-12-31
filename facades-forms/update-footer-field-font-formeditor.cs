// Update Footer Field Font Using FormEditor
//
// Demonstrates how to open a PDF with FormEditor, apply a Times New Roman font to the "Footer" form
// field, optionally set it read‑only, and save the modified document as FooterFont.pdf.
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
        const string outputPath = "FooterFont.pdf";
        const string fieldName = "Footer";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF into FormEditor
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Configure the appearance facade – Times New Roman, size 12, blue colour
            editor.Facade = new FormFieldFacade
            {
                Font = Aspose.Pdf.Facades.FontStyle.TimesRoman, // Times New Roman
                FontSize = 12F,
                TextColor = System.Drawing.Color.Blue
            };

            // Apply the facade to the existing Footer field
            editor.DecorateField(fieldName);

            // Make the field read‑only (optional decoration)
            editor.SetFieldAttribute(fieldName, PropertyFlag.ReadOnly);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Footer field font updated and saved to '{outputPath}'.");
    }
}
