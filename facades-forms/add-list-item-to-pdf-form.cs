// Add List Item to PDF Form Field and Decorate with FormEditor
//
// Shows how to bind a PDF to the FormEditor facade, add a new list item to a list box field, apply
// a visual facade to the field, and save the updated PDF.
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
        const string outputPath = "CitiesUpdated.pdf";
        const string fieldName = "Cities";
        const string newItem = "Metropolis";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the FormEditor facade
            using (FormEditor formEditor = new FormEditor())
            {
                formEditor.BindPdf(inputPath);

                // Add a new list item to the list box field
                formEditor.AddListItem(fieldName, newItem);

                // Define the appearance for the field/items
                formEditor.Facade = new FormFieldFacade
                {
                    // Disambiguate FontStyle by using the Facades enum explicitly
                    Font = Aspose.Pdf.Facades.FontStyle.Helvetica,
                    FontSize = 12,
                    TextColor = System.Drawing.Color.Blue // Fully qualified to avoid ambiguity
                };

                // Apply the facade to the existing field (decorates the newly added item)
                formEditor.DecorateField(fieldName);

                // Save the updated PDF
                formEditor.Save(outputPath);
            }

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
