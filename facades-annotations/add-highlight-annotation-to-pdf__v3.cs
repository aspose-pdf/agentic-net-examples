// Add Highlight Annotation to PDF
//
// Shows how to load a PDF, create a semi‑transparent yellow highlight annotation on a specific
// rectangle of the first page, and save the modified document.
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
        const string highlightedPath = "highlighted.pdf";

        // Verify the source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the PDF document (high‑level API provides annotation support)
        Document pdf = new Document(sourcePath);

        // Define the rectangle (llx, lly, urx, ury) for the highlight on page 1
        // Use Aspose.Pdf.Rectangle to avoid ambiguity with System.Drawing.Rectangle
        Aspose.Pdf.Rectangle highlightRect = new Aspose.Pdf.Rectangle(100, 500, 300, 520);

        // Create a highlight annotation (semi‑transparent yellow)
        // HighlightAnnotation constructor requires the target Page and the rectangle
        HighlightAnnotation highlight = new HighlightAnnotation(pdf.Pages[1], highlightRect)
        {
            // Use Aspose.Pdf.Color to avoid ambiguity with System.Drawing.Color
            Color = Aspose.Pdf.Color.Yellow,
            Opacity = 0.5 // optional – makes the highlight semi‑transparent
        };

        // Add the annotation to the first page (pages are 1‑based)
        pdf.Pages[1].Annotations.Add(highlight);

        // Save the modified PDF
        pdf.Save(highlightedPath);

        Console.WriteLine($"Highlight annotation added and saved to '{highlightedPath}'.");
    }
}
