// Delete a Named Annotation from a PDF using PdfAnnotationEditor
//
// Demonstrates how to bind a PDF file with PdfAnnotationEditor, remove a specific annotation by its
// name, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "draft.pdf";
        const string outputPath = "ModifiedDraft.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does NOT implement IDisposable; do not use a using block.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the source PDF.
        editor.BindPdf(inputPath);

        // Delete the annotation with the specified name.
        editor.DeleteAnnotation("Comment1");

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}