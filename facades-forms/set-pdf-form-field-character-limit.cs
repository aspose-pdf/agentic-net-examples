// Set Zip Code Field Character Limit in PDF Form
//
// Demonstrates loading a PDF with Aspose.Pdf.Facades.FormEditor, applying a maximum character limit
// to a form field, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName = "zipCode";
        const int maxLength = 5;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF into FormEditor
            using (FormEditor formEditor = new FormEditor())
            {
                formEditor.BindPdf(inputPath);

                // Set the character limit for the zipCode field
                formEditor.SetFieldLimit(fieldName, maxLength);

                // Save the updated PDF
                formEditor.Save(outputPath);
            }

            Console.WriteLine($"Field limit applied and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}