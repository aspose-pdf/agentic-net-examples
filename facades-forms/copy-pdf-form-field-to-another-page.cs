// Copy PDF Form Field to Another Page Using FormEditor
//
// Shows how to load a PDF with FormEditor, copy an inner form field to a new field on a specific
// page, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "modified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so use a using block.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF into the FormEditor.
            formEditor.BindPdf(inputPath);

            // Copy the inner field named "Email" to a new field "EmailCopy" on page 3.
            // FormEditor does not have a CopyField method; the correct API is CopyInnerField
            // (or CopyOuterField) which copies the widget of the source field.
            formEditor.CopyInnerField("Email", "EmailCopy", 3);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
