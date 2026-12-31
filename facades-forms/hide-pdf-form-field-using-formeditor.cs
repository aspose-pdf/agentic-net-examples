// Hide a PDF Form Field Using FormEditor
//
// Shows how to bind a PDF with FormEditor, set the appearance of a form field to hidden, and save
// the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // for AnnotationFlags

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output26.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create a FormEditor and bind it to the PDF document
            using (FormEditor formEditor = new FormEditor())
            {
                formEditor.BindPdf(inputPath);

                // Set the appearance of the field named "PhoneNumber" to Hidden
                // SetFieldAppearance expects an AnnotationFlags value (not FieldAppearance)
                formEditor.SetFieldAppearance("PhoneNumber", AnnotationFlags.Hidden);

                // Save the modified PDF
                formEditor.Save(outputPath);
            }

            Console.WriteLine($"Field appearance updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
