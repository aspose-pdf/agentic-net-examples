// Set TextBox Field Value and Tooltip in PDF Form
//
// Demonstrates loading a PDF form, locating a TextBoxField, assigning a value and a tooltip
// (alternate name), and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath  = "FormA.pdf";
        const string outputPath = "FormAUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF form inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the textbox field by its name
            TextBoxField field = doc.Form["Field1"] as TextBoxField;
            if (field == null)
            {
                Console.Error.WriteLine("TextBoxField 'Field1' not found.");
                return;
            }

            // Set the field value
            field.Value = "Value1";

            // Set a tooltip (alternate name) for the field
            field.AlternateName = "Tooltip for Field1";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Form updated and saved to '{outputPath}'.");
    }
}