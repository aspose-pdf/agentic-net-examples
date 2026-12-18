// Link a Popup Annotation to a Highlight Annotation
//
// The example loads a PDF, finds the first HighlightAnnotation, creates a PopupAnnotation with a
// note, links it to the highlight, and saves the result.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "PopupLinked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            HighlightAnnotation targetHighlight = null;
            Page targetPage = null;

            // Search for the first HighlightAnnotation in the document
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation ann in page.Annotations)
                {
                    if (ann is HighlightAnnotation highlight)
                    {
                        targetHighlight = highlight;
                        targetPage = page;
                        break;
                    }
                }
                if (targetHighlight != null) break;
            }

            if (targetHighlight == null)
            {
                Console.Error.WriteLine("No HighlightAnnotation found in the document.");
                return;
            }

            // Define a rectangle for the popup (positioned near the highlight)
            // Aspose.Pdf.Rectangle is used to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle popupRect = new Aspose.Pdf.Rectangle(
                targetHighlight.Rect.LLX,          // left X (reuse highlight left)
                targetHighlight.Rect.LLY - 50,    // lower Y (place below the highlight)
                targetHighlight.Rect.URX,          // right X
                targetHighlight.Rect.LLY - 10     // upper Y
            );

            // Create the PopupAnnotation and link it to the highlight
            PopupAnnotation popup = new PopupAnnotation(targetPage, popupRect)
            {
                // Title property is not available in older Aspose.Pdf versions; omitted.
                Contents = "Review later",
                // Link the popup to the existing highlight annotation
                Parent   = targetHighlight
            };

            // Add the popup annotation to the same page
            targetPage.Annotations.Add(popup);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Popup-linked PDF saved to '{outputPath}'.");
    }
}
