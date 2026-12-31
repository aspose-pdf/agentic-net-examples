// Set Form Field Appearance Using FormEditor
//
// Shows how to load a PDF with FormEditor, apply AnnotationFlags to a form field (DateField) to
// control its appearance, and save the updated document.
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
        const string inputPath = "application_form_v3.pdf";
        const string outputPath = "datefield_appearance.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable – ensure deterministic disposal
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF into the editor
            formEditor.BindPdf(inputPath);

            // Set appearance flags for the form field named "DateField".
            // "Visible" is the default state, so we only need to set the Print flag (or any other desired flags).
            formEditor.SetFieldAppearance("DateField", AnnotationFlags.Print);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with updated field appearance to '{outputPath}'.");
    }
}
