// Set Form Field to Read‑Only Using FormEditor
//
// Demonstrates loading a PDF, binding it to a FormEditor, marking a specific form field as
// read‑only via PropertyFlag, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "invoice.pdf";
        const string outputPath = "final.pdf";
        const string fieldName = "totalAmount"; // name of the form field to modify

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, instantiate directly
        FormEditor formEditor = new FormEditor();

        // Load the PDF document into the FormEditor
        formEditor.BindPdf(inputPath);

        // Set the field to read‑only using the PropertyFlag enumeration via SetFieldAttribute
        formEditor.SetFieldAttribute(fieldName, PropertyFlag.ReadOnly);

        // Save the updated PDF
        formEditor.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
