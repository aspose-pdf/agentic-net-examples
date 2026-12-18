// Add Text and Highlight Annotations to a PDF Page
//
// Demonstrates loading a PDF, adding a text annotation and a highlight annotation to page 8, and
// saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_annotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 8 pages
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document has fewer than 8 pages.");
                return;
            }

            // Get page 8 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[8];

            // ---------- Add a Text Annotation ----------
            // Define the rectangle where the annotation will appear
            Rectangle textRect = new Rectangle(100, 500, 300, 550);
            TextAnnotation textAnno = new TextAnnotation(page, textRect)
            {
                Title = "Note",
                Contents = "This is a text annotation added by Aspose.Pdf.",
                Open = true,
                Icon = TextIcon.Note,
                // Use Aspose.Pdf.Color for cross‑platform compatibility
                Color = Color.Yellow
            };
            page.Annotations.Add(textAnno);

            // ---------- Add a Highlight Annotation ----------
            // Define the rectangle covering the text to be highlighted
            Rectangle highlightRect = new Rectangle(100, 400, 300, 420);
            HighlightAnnotation highlightAnno = new HighlightAnnotation(page, highlightRect)
            {
                // Set the highlight color (solid yellow)
                Color = Color.Yellow
            };
            // Define the quad points for the highlighted area (required for proper rendering)
            highlightAnno.QuadPoints = new Point[]
            {
                new Point(100, 420), // top‑left
                new Point(300, 420), // top‑right
                new Point(300, 400), // bottom‑right
                new Point(100, 400)  // bottom‑left
            };
            page.Annotations.Add(highlightAnno);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}
