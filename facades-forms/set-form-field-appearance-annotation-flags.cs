// Set PDF Form Field Appearance Using Annotation Flags
//
// Shows how to load a PDF with FormEditor, change the appearance of an existing form field by
// applying AnnotationFlags (e.g., Print), and save the modified document.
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
        const string inputPath = "form.pdf";
        const string outputPath = "updated.pdf";
        const string fieldName = "ExistingFieldName"; // replace with the actual field name

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF into FormEditor
        var formEditor = new FormEditor();
        formEditor.BindPdf(inputPath);

        // Set the appearance of the specified field.
        // "Visible" is the default state, so only the Print flag is needed.
        formEditor.SetFieldAppearance(fieldName, AnnotationFlags.Print);

        // Save the modified PDF
        formEditor.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
