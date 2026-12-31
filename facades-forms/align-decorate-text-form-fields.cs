// Align and Style Text Fields with FormEditor
//
// Loads a PDF, binds it to a FormEditor, configures the FormFieldFacade for left alignment and
// visual styling, decorates all text box fields, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output33.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we just instantiate it.
        FormEditor editor = new FormEditor();
        editor.BindPdf(inputPath);

        // Configure the default appearance for text fields via the Facade.
        editor.Facade.Alignment = FormFieldFacade.AlignLeft;               // left alignment (int constant)
        editor.Facade.BorderColor = System.Drawing.Color.LightGray;        // System.Drawing.Color required
        editor.Facade.BackgroundColor = System.Drawing.Color.FromArgb(230, 230, 230); // light gray background
        editor.Facade.FontSize = 12f;                                      // float value
        editor.Facade.BorderStyle = FormFieldFacade.BorderStyleSolid;      // int constant
        editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin;       // float constant

        // Iterate over the document's form fields and decorate only text fields.
        Document doc = editor.Document; // the Document bound to the editor
        if (doc?.Form?.Fields != null)
        {
            foreach (var field in doc.Form.Fields)
            {
                if (field is TextBoxField) // text field type
                {
                    // Apply the facade settings to this field.
                    editor.DecorateField(field.Name);
                }
            }
        }

        // Save the modified PDF.
        editor.Save(outputPath);
        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
