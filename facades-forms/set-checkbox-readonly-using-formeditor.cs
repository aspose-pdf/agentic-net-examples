// Set Checkbox to Read‑Only Using FormEditor
//
// Demonstrates loading a PDF, binding it to FormEditor, setting a checkbox field to read‑only via
// PropertyFlag, and saving the modified document.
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
        const string inputPath = "document.pdf";
        const string outputPath = "output.pdf";
        const string checkBoxName = "CheckBox1"; // replace with the actual field name

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF document into the FormEditor.
            formEditor.BindPdf(inputPath);

            // Set the ReadOnly attribute on the specified checkbox field.
            // The correct API member is SetFieldAttribute, not SetFieldProperty.
            formEditor.SetFieldAttribute(checkBoxName, PropertyFlag.ReadOnly);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Checkbox set to read‑only and saved as '{outputPath}'.");
    }
}
