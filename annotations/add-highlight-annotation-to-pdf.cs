// Add Highlight Annotation with Custom Color to PDF
//
// Demonstrates loading a PDF, creating a HighlightAnnotation with a title and custom orange color,
// adding it to a page, and saving the modified document.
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
        const string inputPath  = "Invoice.pdf";
        const string outputPath = "HighlightedInvoice.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Use the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the rectangle area to be highlighted (coordinates in points)
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 520);

            // Create a HighlightAnnotation, set its title and custom color
            HighlightAnnotation highlight = new HighlightAnnotation(page, rect)
            {
                Title    = "Important",
                // Custom orange color (RGB values are 0‑1)
                Color    = Aspose.Pdf.Color.FromRgb(1.0, 0.6, 0.0),
                // Optional: add a tooltip text
                Contents = "Please review this section."
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(highlight);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Highlighted PDF saved to '{outputPath}'.");
    }
}