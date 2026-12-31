// Set Form Field Appearance Using Annotation Flags
//
// Shows how to load a PDF with FormEditor, apply an AnnotationFlags appearance (e.g., printable) to
// a specific form field, and save the updated document.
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
        const string inputPath = "contract_form_v4.pdf";
        const string outputPath = "approval_appearance.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor does not implement IDisposable.
        FormEditor formEditor = new FormEditor();

        // Load the PDF.
        formEditor.BindPdf(inputPath);

        // Set appearance of the "Approval" field using annotation flags.
        // We make the field printable. Visibility is the default, so no explicit flag is needed.
        formEditor.SetFieldAppearance("Approval", AnnotationFlags.Print);

        // Save the updated PDF.
        formEditor.Save(outputPath);

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
