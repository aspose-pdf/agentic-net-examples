// Set Zip Code Field Character Limit in PDF Form
//
// Shows how to bind a PDF with FormEditor, verify a form field exists, set its maximum character
// limit to 5, and save the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output24.pdf";
        const string zipField = "ZipCode";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF with FormEditor (facade)
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Use the Form facade to check whether the field exists
            using (Form form = new Form())
            {
                form.BindPdf(inputPath);
                if (form.FieldNames.Contains(zipField))
                {
                    // Set the maximum number of characters for the field (5)
                    editor.SetFieldLimit(zipField, 5);
                }
                else
                {
                    Console.Error.WriteLine($"Form field '{zipField}' not found in the PDF.");
                }
            }

            // Save the updated PDF via the editor
            editor.Save(outputPath);
        }
    }
}
