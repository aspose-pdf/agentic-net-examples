// Change Font Size and Appearance of a PDF Form Field
//
// Binds a PDF to the FormEditor facade, configures a new font size and visual style for the "Notes"
// form field, decorates the field, and saves the modified document as FontChanged.pdf.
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
        const string outputPath = "FontChanged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the FormEditor facade
            using (FormEditor editor = new FormEditor())
            {
                editor.BindPdf(inputPath);

                const string fieldName = "Notes";

                // Configure the appearance that will be applied to the field
                editor.Facade = new FormFieldFacade
                {
                    FontSize = 14,
                    BorderColor = System.Drawing.Color.LightGray,
                    BackgroundColor = System.Drawing.Color.FromArgb(230, 230, 242), // light blue
                    BorderWidth = 1,
                    BorderStyle = FormFieldFacade.BorderStyleSolid
                };

                // Apply the configured appearance to the existing field
                editor.DecorateField(fieldName);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
