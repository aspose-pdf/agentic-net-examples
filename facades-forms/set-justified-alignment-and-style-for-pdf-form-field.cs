// Set Justified Alignment and Decorate a PDF Form Field
//
// Shows how to open a PDF with FormEditor, set the Remarks field to justified alignment, apply
// border and background styling, and save the updated document.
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
        const string outputPath = "RemarksJustified.pdf";
        const string fieldName = "Remarks";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (FormEditor editor = new FormEditor())
            {
                // Load the PDF
                editor.BindPdf(inputPath);

                // Set justified alignment for the field (int cast required)
                editor.SetFieldAlignment(fieldName, (int)Aspose.Pdf.HorizontalAlignment.Justify);

                // Configure visual decoration via the Facade (System.Drawing.Color required)
                editor.Facade.BorderColor = System.Drawing.Color.Black;
                editor.Facade.BackgroundColor = System.Drawing.Color.LightGray;
                editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin; // 1.0f equivalent

                // Apply the decoration to the specific field
                editor.DecorateField(fieldName);

                // Save the updated PDF
                editor.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
