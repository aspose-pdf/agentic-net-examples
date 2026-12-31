// Set Maximum Character Limit for PDF Form Field
//
// Demonstrates loading a PDF, binding a FormEditor, applying a maximum character limit to a
// specific form field, and saving the updated document.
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
        const string inputPath = "order_form.pdf";
        const string outputPath = "limited_code.pdf";
        const string fieldName = "ProductCode";
        const int maxLength = 15;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Bind the FormEditor to the loaded document and set the character limit
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(doc);
            // Correct method to set maximum characters for a field
            editor.SetFieldLimit(fieldName, maxLength);
            // Persist the changes
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with limited field to '{outputPath}'.");
    }
}
