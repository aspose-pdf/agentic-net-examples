// Add Orange Text Annotation to PDF using PdfAnnotationEditor
//
// Demonstrates how to add a text annotation to a PDF, set its color to orange, and save the
// document using Aspose.Pdf's PdfAnnotationEditor facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "annotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor is the correct facade for working with annotations.
        // It does NOT implement IDisposable – do NOT wrap in a using block.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();
        editor.BindPdf(inputPath);

        // Define the annotation rectangle (llx, lly, urx, ury).
        Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

        // Create a TextAnnotation on page 1. The constructor requires the target page and the rectangle.
        TextAnnotation txtAnnot = new TextAnnotation(editor.Document.Pages[1], rect)
        {
            Title    = "Note",
            Contents = "This is an orange text annotation.",
            // Set annotation color to orange (RGB 255,165,0).
            Color    = Color.FromRgb(255, 165, 0)
        };

        // Add (or replace) the annotation on the desired page range.
        editor.ModifyAnnotations(1, 1, txtAnnot);

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Text annotation added and saved to '{outputPath}'.");
    }
}
