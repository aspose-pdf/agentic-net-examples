// Center Text in PDF TextBox Field
//
// Shows how to load a PDF, locate a specific TextBox form field, set its horizontal alignment to
// center, assign a value, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // for DefaultAppearance if needed

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "TextBox1";          // name of the textbox field in the PDF
        const string fieldValue = "Centered Text";     // text to place in the field

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdfDoc = new Document(inputPath);
        var form = pdfDoc.Form;

        if (form == null || form.Fields == null)
        {
            Console.Error.WriteLine("No form fields found in the document.");
            return;
        }

        // Retrieve the specific textbox field
        TextBoxField txtField = form[fieldName] as TextBoxField;
        if (txtField == null)
        {
            Console.Error.WriteLine($"Field '{fieldName}' not found or is not a TextBoxField.");
            return;
        }

        // Set horizontal text justification to center
        txtField.TextHorizontalAlignment = Aspose.Pdf.HorizontalAlignment.Center;

        // (Optional) Define appearance – font, size, color – via DefaultAppearance if required
        // txtField.DefaultAppearance = new DefaultAppearance(
        //     FontRepository.FindFont("Helvetica"), 12, System.Drawing.Color.Black);

        // Set the field's value
        txtField.Value = fieldValue;

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
