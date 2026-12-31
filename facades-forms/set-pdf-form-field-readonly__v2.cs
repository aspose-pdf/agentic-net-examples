// Set PDF Form Field to Read‑Only with FormEditor
//
// Demonstrates how to bind a PDF, mark a specific form field as read‑only using PropertyFlag, and
// save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // for PropertyFlag

class Program
{
    static void Main()
    {
        const string inputPath  = "application_form_v7.pdf";
        const string outputPath = "readonly_version.pdf";
        const string fieldName  = "Version";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor implements IDisposable, so use a using block.
            using (FormEditor editor = new FormEditor())
            {
                // Bind the PDF file to the editor.
                editor.BindPdf(inputPath);

                // Set the ReadOnly attribute on the specified field.
                // FormEditor does not have SetFieldProperty; the correct method is SetFieldAttribute.
                editor.SetFieldAttribute(fieldName, PropertyFlag.ReadOnly);

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with read‑only field '{fieldName}' to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
