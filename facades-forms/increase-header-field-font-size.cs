// Increase Header Font Size and Decorate PDF Form Field
//
// Demonstrates how to bind a PDF, enlarge the font of a specific form field, apply border and
// background styling, and save the result using Aspose.Pdf facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "HeaderLarge.pdf";
        const string fieldName = "Header";
        const string tempPath = "temp_header.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // -------------------------------------------------------------------
        // 1. Change the font size of the field using the Form facade (reading API).
        // -------------------------------------------------------------------
        using (Form form = new Form())
        {
            form.BindPdf(inputPath);
            // Get a facade for the specific field.
            FormFieldFacade facade = form.GetFieldFacade(fieldName);
            if (facade == null)
            {
                Console.Error.WriteLine($"Field '{fieldName}' not found.");
                return;
            }

            // Increase the font size.
            facade.FontSize = 24; // points

            // Save to a temporary file – the Form facade does not expose a direct
            // method to update a single field, so we persist the whole document.
            form.Save(tempPath);
        }

        // -------------------------------------------------------------------
        // 2. Decorate the field (border & background) using FormEditor.
        // -------------------------------------------------------------------
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(tempPath);

            // Configure appearance that will be applied to the existing field.
            editor.Facade = new FormFieldFacade
            {
                BorderColor = System.Drawing.Color.Blue,
                BackgroundColor = System.Drawing.Color.LightGray,
                BorderWidth = 2f,
                BorderStyle = FormFieldFacade.BorderStyleSolid
            };

            // Apply the appearance to the field.
            editor.DecorateField(fieldName);

            // Save the final result.
            editor.Save(outputPath);
        }

        // Clean up the temporary file.
        try { File.Delete(tempPath); } catch { /* ignore */ }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
