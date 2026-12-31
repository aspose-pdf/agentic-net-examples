// Set Required Attribute on PDF Form Field
//
// Shows how to load a PDF, mark a form field as required using FormEditor, and save the modified
// document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "draft_form_v2.pdf";
        const string outputPath = "required_phone.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, set the Required flag on the "PhoneNumber" field, and save
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);
            // The correct method to set a field attribute (e.g., Required) is SetFieldAttribute
            formEditor.SetFieldAttribute("PhoneNumber", PropertyFlag.Required);
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Saved required field PDF to '{outputPath}'.");
    }
}
