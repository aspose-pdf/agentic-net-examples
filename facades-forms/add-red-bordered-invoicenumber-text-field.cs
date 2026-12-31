// Add Text Field with Red Border and Character Limit
//
// Shows how to bind an existing PDF, add a text field named InvoiceNumber on page 1, apply a red
// border, limit the input to 12 characters, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "output097.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Create a FormEditor instance and bind the existing PDF.
        FormEditor formEditor = new FormEditor();
        formEditor.BindPdf(sourcePath);

        // Define the appearance that will be applied to the new field.
        // Here we only set the border colour to red; other appearance properties can be added as needed.
        formEditor.Facade = new FormFieldFacade
        {
            BorderColor = System.Drawing.Color.Red,
            BorderWidth = FormFieldFacade.BorderWidthThin,
            BorderStyle = FormFieldFacade.BorderStyleSolid
        };

        // Add a text field named "InvoiceNumber" on page 1.
        // Coordinates are expressed as floats: lower‑left (llx, lly) and upper‑right (urx, ury).
        formEditor.AddField(FieldType.Text, "InvoiceNumber", 1, 100f, 120f, 250f, 140f);

        // Apply the previously defined facade to the newly created field.
        formEditor.DecorateField("InvoiceNumber");

        // Limit the field to a maximum of 12 characters.
        formEditor.SetFieldLimit("InvoiceNumber", 12);

        // Save the modified PDF.
        formEditor.Save(outputPath);
        formEditor.Close();

        Console.WriteLine($"PDF with bound field saved as '{outputPath}'.");
    }
}
