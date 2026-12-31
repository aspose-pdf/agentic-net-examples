// Set Signature Field Appearance in PDF
//
// Shows how to open a PDF, use FormEditor to set the appearance of a form field (Signature) with
// AnnotationFlags, and save the modified document.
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
        const string inputPath = "report.pdf";
        const string outputPath = "signed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and edit form fields using FormEditor (Facades API)
        using (FormEditor formEditor = new FormEditor())
        {
            formEditor.BindPdf(inputPath);

            // Set the appearance of the form field named "Signature"
            // Visibility is the default state; we only need to ensure it is printable.
            formEditor.SetFieldAppearance("Signature", AnnotationFlags.Print);

            // Save the modified PDF
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
