// Add Free Text Annotation to PDF Page Using PdfContentEditor
//
// Demonstrates loading a PDF with PdfContentEditor, creating a free‑text annotation on page 2 with
// a custom rectangle and appearance, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color in DefaultAppearance
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF using PdfContentEditor (facade API).
        var editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Define a rectangle for the free‑text annotation on page 2.
        // Aspose.Pdf.Rectangle constructor: (llx, lly, urx, ury).
        Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

        // Create the free‑text annotation.
        // The third argument must be a DefaultAppearance, not a plain string.
        var freeText = new FreeTextAnnotation(editor.Document.Pages[2], rect,
            new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black))
        {
            Contents = "This is a free‑text annotation.",
            // Background colour of the annotation.
            Color = Aspose.Pdf.Color.Yellow
        };

        // Add the annotation to page 2.
        editor.Document.Pages[2].Annotations.Add(freeText);

        // Save the modified PDF.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Free‑text annotation added and saved to '{outputPath}'.");
    }
}