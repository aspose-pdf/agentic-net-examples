// Set Form Field to Read‑Only Using FormEditor
//
// Demonstrates loading a PDF, binding it to FormEditor, setting the ReadOnly flag on a specific
// form field, and saving the modified document.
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
        const string inputPath  = "contract_form.pdf";
        const string outputPath = "readonly_id.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable – use a using block
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF into the editor
            formEditor.BindPdf(inputPath);

            // Set the ReadOnly flag on the form field named "ContractID"
            // The correct API is SetFieldAttribute(string fieldName, PropertyFlag flag)
            formEditor.SetFieldAttribute("ContractID", PropertyFlag.ReadOnly);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Read‑only PDF saved to '{outputPath}'.");
    }
}
