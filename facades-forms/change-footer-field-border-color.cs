// Change Footer Field Border Color Using FormEditor
//
// Shows how to verify a form field exists and then modify its border and background colors with
// FormEditor and FormFieldFacade, saving the updated PDF as FooterBorder.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // kept for possible other usages, but colors are fully qualified
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FooterBorder.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Verify that the field "Footer" exists using the Form facade (reading is not done via FormEditor)
        using (var form = new Form())
        {
            form.BindPdf(inputPath);
            if (!form.FieldNames.Contains("Footer"))
            {
                Console.Error.WriteLine("Form field 'Footer' not found.");
                return;
            }
        }

        // Edit the appearance of the existing field with FormEditor
        using (var editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Configure the decoration that will be applied to the field
            editor.Facade = new FormFieldFacade
            {
                BorderColor = System.Drawing.Color.Gray,
                BorderWidth = 1,               // 1 point width
                BackgroundColor = System.Drawing.Color.LightGray
            };

            // Apply the decoration to the field named "Footer"
            editor.DecorateField("Footer");

            // Save the modified PDF
            editor.Save(outputPath);
        }
    }
}
