// Delete Highlight Annotations from PDF
//
// Shows how to bind an existing PDF with PdfAnnotationEditor, remove all highlight annotations, and
// save the updated document as a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "report.pdf";
        const string outputPath = "UpdatedReport.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does not implement IDisposable, so we instantiate it directly
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the existing PDF document
        editor.BindPdf(inputPath);

        // Delete all annotations of type "Highlight"
        editor.DeleteAnnotations("Highlight");

        // Save the modified PDF to a new file
        editor.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}