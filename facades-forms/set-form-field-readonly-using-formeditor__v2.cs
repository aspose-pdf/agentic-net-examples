// Set Form Field to Read‑Only Using FormEditor
//
// Demonstrates how to load a PDF form, mark a specific field ("Status") as read‑only using the
// FormEditor facade, and save the updated document.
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
        const string inputPath  = "draft_form_v3.pdf";
        const string outputPath = "readonly_status.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor implements IDisposable, so wrap it in a using block.
            using (FormEditor formEditor = new FormEditor())
            {
                // Load the PDF document.
                formEditor.BindPdf(inputPath);

                // Set the "ReadOnly" attribute on the field named "Status".
                // The correct API member is SetFieldAttribute, not SetFieldProperty.
                formEditor.SetFieldAttribute("Status", PropertyFlag.ReadOnly);

                // Save the modified PDF.
                formEditor.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with read‑only field: '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
