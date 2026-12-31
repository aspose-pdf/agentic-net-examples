// Decorate PDF Text Fields with Font Size Using FormEditor
//
// Loads a PDF, binds a FormEditor, sets the FormFieldFacade font size to 14 points (and other
// appearance options), decorates all text box fields, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Drawing;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output17.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document to enumerate its form fields.
        Document doc = new Document(inputPath);

        // Create FormEditor, bind the PDF and decorate text fields.
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Configure the appearance that will be applied to each text field.
            editor.Facade.FontSize = 14f;                     // 14 points
            editor.Facade.BorderColor = System.Drawing.Color.Black;   // fully qualified to avoid ambiguity
            editor.Facade.BackgroundColor = System.Drawing.Color.LightGray; // fully qualified
            editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin; // optional
            editor.Facade.BorderStyle = FormFieldFacade.BorderStyleSolid; // optional

            // Iterate over all form fields in the document.
            foreach (var field in doc.Form.Fields)
            {
                // Target only text box fields.
                if (field is TextBoxField)
                {
                    // Apply the previously configured facade to this field.
                    editor.DecorateField(field.PartialName);
                }
            }

            // Save the updated PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved decorated PDF to '{outputPath}'.");
    }
}
