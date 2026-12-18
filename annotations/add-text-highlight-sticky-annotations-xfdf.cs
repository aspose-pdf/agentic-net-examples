// Add Text, Highlight, and Sticky Note Annotations and Export to XFDF
//
// The example loads a PDF, adds free‑text, highlight, and sticky‑note annotations, exports all
// annotations to XFDF using a MemoryStream, and saves the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // ---------- Add a free‑text annotation ----------
            Aspose.Pdf.Rectangle freeTextRect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);
            // DefaultAppearance requires a System.Drawing.Color, not Aspose.Pdf.Color
            DefaultAppearance freeTextAppearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Black);
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, freeTextRect, freeTextAppearance)
            {
                Contents = "Added free text annotation",
                // Background colour of the annotation is set via the Color property (Aspose.Pdf.Color)
                Color = Aspose.Pdf.Color.Blue
            };
            page.Annotations.Add(freeText);

            // ---------- Add a highlight annotation ----------
            Aspose.Pdf.Rectangle highlightRect = new Aspose.Pdf.Rectangle(100, 500, 300, 520);
            HighlightAnnotation highlight = new HighlightAnnotation(page, highlightRect)
            {
                Color = Aspose.Pdf.Color.Yellow,
                Contents = "Important"
            };
            page.Annotations.Add(highlight);

            // ---------- Add a sticky‑note (text annotation) ----------
            Aspose.Pdf.Rectangle stickyRect = new Aspose.Pdf.Rectangle(400, 600, 420, 620);
            TextAnnotation sticky = new TextAnnotation(page, stickyRect)
            {
                Title = "Note",
                Contents = "This is a sticky note",
                Icon = TextIcon.Comment,
                Open = false
            };
            page.Annotations.Add(sticky);

            // ---------- Export all annotations to XFDF via MemoryStream ----------
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // ExportAnnotationsToXfdf writes XFDF to a stream (no XfdfSaveOptions class exists)
                doc.ExportAnnotationsToXfdf(xfdfStream);

                // Reset position to read the XFDF content (optional demonstration)
                xfdfStream.Position = 0;
                using (StreamReader reader = new StreamReader(xfdfStream))
                {
                    string xfdfContent = reader.ReadToEnd();
                    Console.WriteLine("Exported XFDF:");
                    Console.WriteLine(xfdfContent);
                }
            }

            // ---------- Save the modified PDF ----------
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
