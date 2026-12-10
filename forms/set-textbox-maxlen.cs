// Set Max Length of PDF TextBox Field
//
// Shows how to retrieve a TextBox form field from a PDF, set its maximum character length to 10
// using the MaxLen property, and save the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "limit_set.pdf";
        const string fieldName = "myTextBox";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the textbox field by its name (nullable reference to silence CS8600)
            TextBoxField? txtField = doc.Form[fieldName] as TextBoxField;
            if (txtField == null)
            {
                Console.Error.WriteLine($"TextBoxField '{fieldName}' not found.");
                return;
            }

            // Set the maximum allowed characters to 10 (use MaxLen, not MaxLength)
            txtField.MaxLen = 10;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with MaxLen set to 10 as '{outputPath}'.");
    }
}