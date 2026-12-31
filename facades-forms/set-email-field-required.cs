// Set Required Flag on PDF Form Field
//
// Demonstrates loading a PDF, binding it to FormEditor, setting the Required property flag on the
// "Email" form field, and saving the updated document.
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
        const string inputPath = "application_form_v6.pdf";
        const string outputPath = "required_email2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the document to FormEditor
            formEditor.BindPdf(doc);
            // Set the Required flag on the "Email" field (no boolean argument)
            formEditor.SetFieldAttribute("Email", PropertyFlag.Required);
            // Save the updated PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Saved required email PDF to '{outputPath}'.");
    }
}
