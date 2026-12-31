// Set Character Limit for PDF Form Field
//
// Shows how to bind a PDF form, apply a maximum character length to a specific form field, and save
// the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "invoice_form.pdf";
        const string outputPath = "taxid_limited.pdf";
        const string fieldName  = "TaxID";
        const int    maxLength  = 8;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the FormEditor facade
            FormEditor formEditor = new FormEditor();
            formEditor.BindPdf(inputPath);

            // Set a character limit of 8 for the "TaxID" field
            formEditor.SetFieldLimit(fieldName, maxLength);

            // Save the modified PDF
            formEditor.Save(outputPath);

            Console.WriteLine($"Field limit applied and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}