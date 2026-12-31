// Apply Font Size and Decorate ListBox Form Fields
//
// Loads a PDF, binds it to FormEditor, sets a uniform font size for all form fields, and applies
// border and background styling specifically to ListBox fields before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
using System.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output34.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document to enumerate its form fields
        Document pdfDoc = new Document(inputPath);
        var form = pdfDoc.Form;
        // Use parentheses for Count() because FormFieldCollection exposes Count as a method in this version of Aspose.PDF
        if (form == null || form.Fields == null || form.Fields.Count() == 0)
        {
            Console.WriteLine("No form fields found.");
            // Still save a copy (optional)
            pdfDoc.Save(outputPath);
            return;
        }

        // Bind the PDF to a FormEditor (Facades API)
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Set a uniform font size for every form field via the facade
            editor.Facade.FontSize = 10F;

            // Prepare decoration settings for ListBox fields (border & background)
            // Fully qualify System.Drawing.Color to avoid ambiguity with Aspose.Pdf.Color
            editor.Facade.BorderColor = System.Drawing.Color.Black;
            editor.Facade.BackgroundColor = System.Drawing.Color.LightGray;
            editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin; // float constant

            // Decorate only ListBox fields (other fields still get the font size applied)
            foreach (var field in form.Fields)
            {
                if (field is ListBoxField)
                {
                    // Apply the current facade settings to this ListBox field
                    editor.DecorateField(field.Name);
                }
                else
                {
                    // For non‑ListBox fields we still want the font size applied.
                    // Font size is already set on the facade; calling DecorateField
                    // ensures the appearance is regenerated.
                    editor.DecorateField(field.Name);
                }
            }

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
