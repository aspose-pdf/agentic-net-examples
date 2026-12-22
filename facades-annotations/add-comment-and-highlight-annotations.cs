// Add Comment and Highlight Annotations to PDF
//
// Demonstrates how to load a PDF with Aspose.Pdf, add a text (sticky‑note) annotation and a
// highlight annotation to a page, and save the annotated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "annotated.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDF document.
        Document pdf = new Document(sourcePath);

        // Add a comment (sticky‑note) annotation on page 1.
        // Rectangle is defined as (llx, lly, urx, ury).
        Aspose.Pdf.Rectangle commentRect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);
        TextAnnotation comment = new TextAnnotation(pdf.Pages[1], commentRect)
        {
            Contents = "Sample comment",
            Title = "Note"
        };
        pdf.Pages[1].Annotations.Add(comment);

        // Add a highlight annotation on page 1.
        Aspose.Pdf.Rectangle highlightRect = new Aspose.Pdf.Rectangle(100, 400, 300, 420);
        HighlightAnnotation highlight = new HighlightAnnotation(pdf.Pages[1], highlightRect)
        {
            Color = Aspose.Pdf.Color.Yellow // Highlight colour.
        };
        pdf.Pages[1].Annotations.Add(highlight);

        // Save the modified PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}
