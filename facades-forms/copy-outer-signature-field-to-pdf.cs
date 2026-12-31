// Copy Signature Field to PDF Using FormEditor
//
// Demonstrates how to bind a PDF to a FormEditor, copy an outer signature field from a template
// PDF, and save the resulting signed document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath   = "source.pdf";
        const string templatePath = "template.pdf";
        const string outputPath   = "signed.pdf";

        // Verify that the required files exist
        if (!File.Exists(sourcePath) || !File.Exists(templatePath))
        {
            Console.Error.WriteLine("source.pdf or template.pdf not found.");
            return;
        }

        // Bind the target PDF (source.pdf) to a FormEditor instance
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(sourcePath);

            // Copy only the outer field named "Signature" from the template PDF
            // FormEditor provides CopyOuterField for this purpose.
            formEditor.CopyOuterField(templatePath, "Signature");

            // Save the resulting PDF with the copied signature field on page 1
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
