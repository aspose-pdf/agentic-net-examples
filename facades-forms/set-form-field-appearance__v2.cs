// Set Form Field Appearance Using Annotation Flags
//
// Shows how to load a PDF, apply annotation flags to a specific form field (e.g., make it
// printable) with FormEditor, and save the updated document.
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
        const string inputPath = "feedback_form_v2.pdf";
        const string outputPath = "comments_appearance.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable; wrap it in a using block for deterministic disposal.
        using (FormEditor formEditor = new FormEditor())
        {
            // Load the PDF document.
            formEditor.BindPdf(inputPath);

            // Define the desired annotation flags for the "Comments" field.
            // Use Print flag to make the field printable; visibility is the default state.
            AnnotationFlags flags = AnnotationFlags.Print;

            // Apply the appearance flags to the specified form field.
            formEditor.SetFieldAppearance("Comments", flags);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with updated field appearance to '{outputPath}'.");
    }
}
