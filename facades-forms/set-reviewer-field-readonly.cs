// Set PDF Form Field to Read‑Only Using FormEditor
//
// Shows how to load a PDF, mark a specific form field as read‑only with FormEditor, and save the
// resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "feedback_form_v3.pdf";
        const string outputPath = "readonly_reviewer.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable, so we instantiate it directly.
        FormEditor formEditor = new FormEditor();

        // Load the PDF into the editor.
        formEditor.BindPdf(inputPath);

        // Set the "Reviewer" field to read‑only using the PropertyFlag enum.
        // The correct method on FormEditor is SetFieldAttribute, not SetFieldProperty.
        formEditor.SetFieldAttribute("Reviewer", PropertyFlag.ReadOnly);

        // Save the updated PDF.
        formEditor.Save(outputPath);

        // Release any resources held by the editor.
        formEditor.Close();

        Console.WriteLine($"Read‑only PDF saved as '{outputPath}'.");
    }
}
