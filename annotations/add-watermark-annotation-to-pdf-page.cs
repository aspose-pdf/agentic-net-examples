// Add Watermark Annotation with Opacity to PDF Page
//
// Demonstrates loading a PDF, creating a WatermarkAnnotation with 50% opacity and custom text on
// page 9, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string watermarkText = "Custom Watermark";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document contains fewer than 9 pages.");
                return;
            }

            // Get page 9
            Page page = doc.Pages[9];

            // Define the rectangle where the watermark will appear (coordinates are in points)
            Rectangle rect = new Rectangle(100, 400, 400, 500);

            // Create the watermark annotation (no Text property – use SetTextAndState instead)
            WatermarkAnnotation watermark = new WatermarkAnnotation(page, rect)
            {
                Opacity = 0.5 // 50% opacity
            };

            // Define the visual style of the watermark text
            TextState textState = new TextState(watermarkText)
            {
                FontSize = 36,
                ForegroundColor = Color.Gray // optional colour
            };

            // Apply the text and its style to the annotation
            watermark.SetTextAndState(new[] { watermarkText }, textState);

            // Add the annotation to the page
            page.Annotations.Add(watermark);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
