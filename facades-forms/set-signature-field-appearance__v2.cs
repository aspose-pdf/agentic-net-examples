// Set Signature Field Appearance with FormEditor
//
// Shows how to load a PDF, bind it to FormEditor, apply AnnotationFlags to a signature form field,
// and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;          // FormEditor
using Aspose.Pdf.Annotations;      // AnnotationFlags

class Program
{
    static void Main()
    {
        const string inputPath  = "application_form_v2.pdf";
        const string outputPath = "signature_appearance.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create FormEditor and bind the source PDF
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);

            // Define the annotation flags you want for the signature field
            // Example: make the field printable (no "Visible" flag exists)
            AnnotationFlags flags = AnnotationFlags.Print;

            // Apply the appearance flags to the "Signature" field
            // The overload takes only the field name and the flags.
            formEditor.SetFieldAppearance("Signature", flags);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Signature appearance applied and saved to '{outputPath}'.");
    }
}
