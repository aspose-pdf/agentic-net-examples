// Copy Outer Form Field from Template to PDF Page
//
// Shows how to bind a source PDF to FormEditor, copy an outer form field from a template PDF onto a
// specific page, and save the stamped document.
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
        const string outputPath   = "stamped.pdf";
        const string fieldName    = "ApprovalStamp";
        const int    targetPage   = 3;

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

        try
        {
            // FormEditor implements IDisposable, so we use a using block.
            using (FormEditor formEditor = new FormEditor())
            {
                // Bind the source PDF to the editor.
                formEditor.BindPdf(sourcePath);

                // Copy the outer field 'ApprovalStamp' from the template PDF onto the specified page.
                // The correct method name is CopyOuterField (there is no CopyField).
                formEditor.CopyOuterField(templatePath, fieldName, targetPage);

                // Save the resulting PDF.
                formEditor.Save(outputPath);
            }

            Console.WriteLine($"Field '{fieldName}' copied to page {targetPage} and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
