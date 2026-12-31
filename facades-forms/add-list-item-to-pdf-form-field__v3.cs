// Add List Item to PDF Form Field and Decorate It
//
// Shows how to load a PDF, add a new list item to an existing list box or combo box form field,
// apply visual styling, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "Options.pdf";
        const string outputPath = "OptionsUpdated.pdf";
        const string fieldName = "Options"; // name of the list field in the PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block
        using (FormEditor editor = new FormEditor())
        {
            try
            {
                // Load the PDF document
                editor.BindPdf(inputPath);

                // Add a new list item to the existing ListBox/ComboBox field
                // The overload takes only two arguments: field name and the item value/display text
                editor.AddListItem(fieldName, "Extra");

                // Set visual appearance for the field (border, background, text color)
                editor.Facade = new FormFieldFacade
                {
                    BorderColor = Color.DarkGray,
                    BackgroundColor = Color.LightGray,
                    TextColor = Color.Blue,
                    BorderWidth = 1,
                    BorderStyle = FormFieldFacade.BorderStyleSolid,
                    FontSize = 10,
                    Alignment = FormFieldFacade.AlignLeft
                };

                // Apply the appearance to the existing field
                editor.DecorateField(fieldName);

                // Save the updated PDF
                editor.Save(outputPath);
                Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
