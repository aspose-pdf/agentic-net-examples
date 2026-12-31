// Set Form Field Visibility to Visible Using FormEditor
//
// Shows how to load a PDF, bind it with FormEditor, set a form field's appearance to visible, and
// save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output9.pdf";
        const string fieldName = "EmailAddress";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so use a using block.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF document.
            formEditor.BindPdf(inputPath);

            // Visibility is the default state for a form field. The "Visible" flag does not exist
            // in Aspose.Pdf.Annotations.AnnotationFlags, so we use the default flag (value 0) or
            // AnnotationFlags.Default to keep the field visible.
            formEditor.SetFieldAppearance(fieldName, (int)AnnotationFlags.Default);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' set to Visible and saved as '{outputPath}'.");
    }
}
