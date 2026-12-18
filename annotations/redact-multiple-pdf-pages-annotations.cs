// Add Redaction Annotations to Multiple PDF Pages
//
// Shows how to load a PDF, place redaction annotations on several pages, apply the redactions, and
// save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // for TextState and FontStyles

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "redacted_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // === Page 1: add a redaction rectangle ===
            // Aspose.Pdf uses 1‑based page indexing
            Page page1 = doc.Pages[1];
            // Define the area to be redacted (llx, lly, urx, ury)
            Rectangle rect1 = new Rectangle(100, 500, 300, 550);
            RedactionAnnotation redaction1 = new RedactionAnnotation(page1, rect1)
            {
                // Optional: set the fill color of the redacted area
                FillColor = Color.Black,
                // Optional: overlay text that will appear after redaction
                OverlayText = "CONFIDENTIAL"
                // Note: OverlayTextState is not available in older versions; omitted.
            };
            page1.Annotations.Add(redaction1);

            // === Page 2: add two separate redaction rectangles ===
            Page page2 = doc.Pages[2];

            Rectangle rect2a = new Rectangle(50, 700, 250, 750);
            RedactionAnnotation redaction2a = new RedactionAnnotation(page2, rect2a)
            {
                FillColor = Color.Black,
                OverlayText = "REDACTED"
            };
            page2.Annotations.Add(redaction2a);

            Rectangle rect2b = new Rectangle(300, 400, 500, 450);
            RedactionAnnotation redaction2b = new RedactionAnnotation(page2, rect2b)
            {
                FillColor = Color.Black,
                OverlayText = "REDACTED"
            };
            page2.Annotations.Add(redaction2b);

            // === Page 3 (if it exists): add a redaction ===
            if (doc.Pages.Count >= 3)
            {
                Page page3 = doc.Pages[3];
                Rectangle rect3 = new Rectangle(150, 200, 350, 250);
                RedactionAnnotation redaction3 = new RedactionAnnotation(page3, rect3)
                {
                    FillColor = Color.Black,
                    OverlayText = "REMOVED"
                };
                page3.Annotations.Add(redaction3);
            }

            // Apply all redaction annotations. Older versions of Aspose.Pdf do not expose Document.Redact().
            // Instead, invoke Redact() on each RedactionAnnotation.
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is RedactionAnnotation redAnnot)
                    {
                        redAnnot.Redact();
                    }
                }
            }

            // Save the redacted PDF. Save is called inside the using block.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
    }
}
