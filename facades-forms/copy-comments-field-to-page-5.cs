// Copy Outer Form Field to Specific Page
//
// Shows how to bind a PDF with FormEditor, copy an outer form field from a template PDF to a chosen
// page, and save the modified document.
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
        const string sourcePath   = "source.pdf";
        const string templatePath = "template.pdf";
        const string outputPath   = "comments.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template file not found: {templatePath}");
            return;
        }

        // FormEditor does not implement IDisposable, so no using block is needed.
        FormEditor formEditor = new FormEditor();

        // Bind the source PDF to the editor.
        formEditor.BindPdf(sourcePath);

        // Copy the outer field named "Comments" from the template PDF to page 5 of the bound document.
        // Use CopyOuterField – the correct FormEditor method for copying an outer (top‑level) field.
        formEditor.CopyOuterField(templatePath, "Comments", 5);

        // Save the modified PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"Field copied and saved to '{outputPath}'.");
    }
}
