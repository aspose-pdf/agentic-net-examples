// Copy Outer Form Field to Specific Page
//
// Shows how to bind a PDF, copy an outer form field from a template PDF onto a designated page, and
// save the modified document using Aspose.Pdf.Facades.FormEditor.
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
        const string outputPath   = "initials.pdf";
        const string fieldName    = "Initials";
        const int    targetPage   = 4;

        // Verify that the required files exist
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

        // FormEditor implements IDisposable – use a using block
        using (var formEditor = new FormEditor())
        {
            // Bind the source PDF to the editor
            formEditor.BindPdf(sourcePath);

            // Copy the outer field named "Initials" from the template PDF onto page 4 of the source PDF
            // The correct method is CopyOuterField (there is no CopyField method).
            formEditor.CopyOuterField(templatePath, fieldName, targetPage);

            // Save the resulting PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' copied to page {targetPage} and saved as '{outputPath}'.");
    }
}
