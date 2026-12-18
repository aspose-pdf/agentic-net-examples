// Add Watermark Annotations with Varying Opacity to PDF Pages
//
// The example loads an existing PDF, adds WatermarkAnnotation objects with different opacity levels
// to pages 18‑20, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // needed for TextState

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 20 pages
            if (doc.Pages.Count < 20)
            {
                Console.Error.WriteLine("Document does not contain pages 18‑20.");
                return;
            }

            // Define a rectangle that covers the whole page (llx, lly, urx, ury)
            // Using fully qualified type to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle pageRect = new Aspose.Pdf.Rectangle(0, 0, 595, 842); // A4 size in points

            // Page 18 – low opacity
            AddWatermark(doc.Pages[18], pageRect, 0.3f, "Confidential");

            // Page 19 – medium opacity
            AddWatermark(doc.Pages[19], pageRect, 0.5f, "Confidential");

            // Page 20 – high opacity
            AddWatermark(doc.Pages[20], pageRect, 0.7f, "Confidential");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }

    // Helper method to create and attach a WatermarkAnnotation
    static void AddWatermark(Page page, Aspose.Pdf.Rectangle rect, float opacity, string text)
    {
        // Create the watermark annotation – only Opacity is directly settable
        WatermarkAnnotation watermark = new WatermarkAnnotation(page, rect)
        {
            Opacity = opacity
        };

        // NOTE: WatermarkAnnotation does not expose a Rotate property. If rotation is required,
        // use a WatermarkArtifact instead. Here we keep the annotation unrotated.

        // Define visual appearance via TextState
        TextState ts = new TextState
        {
            FontSize = 48,
            // Light gray color (values are 0‑1 range for FromRgb)
            ForegroundColor = Color.FromRgb(0.8, 0.8, 0.8)
        };

        // Apply the text and its style to the annotation
        watermark.SetTextAndState(new[] { text }, ts);

        // Add the annotation to the page's annotation collection
        page.Annotations.Add(watermark);
    }
}
