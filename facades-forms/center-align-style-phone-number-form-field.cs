// Center Align and Style PDF Form Field
//
// Shows how to load a PDF, configure the FormFieldFacade to center‑align a field, apply border and
// background colors, decorate the "PhoneNumber" form field, and save the modified document.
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
        const string outputPath = "output16.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor implements IDisposable – use a using block.
            using (FormEditor editor = new FormEditor())
            {
                // Bind the source PDF.
                editor.BindPdf(inputPath);

                // Configure appearance on the editor's Facade.
                // Use fully‑qualified System.Drawing.Color to avoid the ambiguous Color between
                // System.Drawing and Aspose.Pdf namespaces.
                editor.Facade.BorderColor = System.Drawing.Color.LightGray;
                editor.Facade.BackgroundColor = System.Drawing.Color.FromArgb(230, 230, 230);
                editor.Facade.FontSize = 12F;
                // Alignment is an int constant, not an enum.
                editor.Facade.Alignment = FormFieldFacade.AlignCenter;

                // Apply the configured appearance to the specific field.
                editor.DecorateField("PhoneNumber");

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Successfully saved: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
