// Add FreeText Annotation with Border to PDF
//
// The example loads an existing PDF, creates a FreeText annotation with custom appearance and a
// rectangular border, adds it to the first page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // FreeTextAnnotation, Border, DefaultAppearance
using Aspose.Pdf.Text;       // not used directly but kept for completeness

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the first page
            Page page = doc.Pages[1];

            // Define a rectangle where the text will appear (coordinates are in points)
            // Lower‑left X, Lower‑left Y, Upper‑right X, Upper‑right Y
            var rect = new Rectangle(100, 680, 300, 720);

            // Build the default appearance (font, size, colour) required by FreeTextAnnotation
            var appearance = new DefaultAppearance(
                "Arial",
                12,
                System.Drawing.Color.Black);

            // Create a FreeTextAnnotation – this type supports borders and background colours
            var freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                // The visible text of the annotation
                Contents = "Sample text with border",
                // Background colour (fills the annotation rectangle)
                Color = Color.LightGray // Aspose.Pdf.Color
            };

            // Configure the border – Border requires the parent annotation in its ctor
            freeText.Border = new Border(freeText) { Width = 1 };

            // Add the annotation to the page
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
