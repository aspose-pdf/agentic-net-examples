// Update PDF Form Field Appearance with FormEditor
//
// Shows how to open an existing PDF, change the border, background, and text colors of a specific
// form field using FormEditor and FormFieldFacade, and then save the modified document.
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
        const string outputPath = "Updated.pdf";
        const string fieldName = "Address";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor implements IDisposable, so wrap it in a using block
            using (FormEditor editor = new FormEditor())
            {
                // Load the existing PDF
                editor.BindPdf(inputPath);

                // Configure the appearance that will be applied to the field
                editor.Facade = new FormFieldFacade
                {
                    // Border color – blue
                    BorderColor = System.Drawing.Color.Blue,
                    // Background color – light gray
                    BackgroundColor = System.Drawing.Color.LightGray,
                    // Text (font) color – a darker shade of blue
                    TextColor = System.Drawing.Color.FromArgb(0, 0, 128),
                    // Optional: keep default border width and style
                    BorderWidth = FormFieldFacade.BorderWidthThin,
                    BorderStyle = FormFieldFacade.BorderStyleSolid
                };

                // Apply the facade to the existing field "Address"
                editor.DecorateField(fieldName);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
