// Set Maximum Character Limit for PDF Form Field
//
// Demonstrates how to load a PDF, bind it with FormEditor, set a 20‑character limit on the
// "Username" form field, and save the updated document.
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
        const string inputPath = "registration_form.pdf";
        const string outputPath = "limited_username.pdf";
        const string fieldName = "Username";
        const int maxLength = 20;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document and edit the form field using FormEditor
        using (Document doc = new Document(inputPath))
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(doc);
            // Set the maximum character limit for the specified field
            editor.SetFieldLimit(fieldName, maxLength);
            // Persist the changes
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with limited '{fieldName}' field to '{outputPath}'.");
    }
}
