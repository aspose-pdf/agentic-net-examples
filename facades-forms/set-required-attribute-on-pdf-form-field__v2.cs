// Set Required Flag on PDF Form Field
//
// Shows how to load a PDF with FormEditor, mark the "InvoiceDate" field as required using
// PropertyFlag, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "invoice_template.pdf";
        const string outputPath = "required_date.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF into FormEditor
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);

            // Set the Required flag on the "InvoiceDate" field
            // FormEditor uses SetFieldAttribute for property flags.
            formEditor.SetFieldAttribute("InvoiceDate", PropertyFlag.Required);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with required field to '{outputPath}'.");
    }
}
