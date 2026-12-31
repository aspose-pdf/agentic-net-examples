// Set Justified Alignment for a PDF Form Field
//
// Opens a PDF, configures a FormFieldFacade with justified text alignment and visual styling,
// applies it to the "Description" form field, and saves the modified document as
// DescriptionJustified.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Drawing;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "DescriptionJustified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor is the correct facade for editing form fields.
            using (FormEditor editor = new FormEditor())
            {
                editor.BindPdf(inputPath);

                // Decoration settings – System.Drawing.Color is required.
                editor.Facade = new FormFieldFacade
                {
                    BorderColor = Color.Black,
                    BackgroundColor = Color.LightGray,
                    BorderWidth = FormFieldFacade.BorderWidthThin,
                    BorderStyle = FormFieldFacade.BorderStyleSolid,
                    // The library does not expose a named constant for justified alignment.
                    // Use the integer value (3) that represents justification.
                    Alignment = 3 // justified text alignment
                };

                // Apply the facade settings to the existing "Description" field.
                editor.DecorateField("Description");

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Saved justified PDF to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
