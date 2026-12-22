// Delete a Named Annotation from a PDF using PdfAnnotationEditor
//
// Demonstrates how to bind a PDF file with PdfAnnotationEditor, remove a specific annotation by its
// name, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "draft.pdf";
        const string outputPath = "ModifiedDraft.pdf";
        const string annotationName = "Comment1";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does not implement IDisposable, so a using block is not required.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the source PDF document.
        editor.BindPdf(inputPath);

        // Delete the annotation identified by its name.
        editor.DeleteAnnotation(annotationName);

        // Save the modified PDF to a new file.
        editor.Save(outputPath);

        Console.WriteLine($"Annotation \"{annotationName}\" deleted. Saved as \"{outputPath}\".");
    }
}