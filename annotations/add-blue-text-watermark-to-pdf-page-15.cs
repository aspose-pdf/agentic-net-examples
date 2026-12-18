// Add Blue Text Watermark to Page 15 of a PDF
//
// Demonstrates loading a PDF, creating a WatermarkAnnotation with 24‑point blue text on page 15,
// and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // for TextState and Color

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
            // Ensure the document has at least 15 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document does not contain page 15.");
                return;
            }

            // Get page 15
            Page page = doc.Pages[15];

            // Define the rectangle where the watermark will be placed (centered on the page).
            Rectangle rect = new Rectangle(
                page.PageInfo.Width / 2 - 150,   // lower‑left X
                page.PageInfo.Height / 2 - 50,   // lower‑left Y
                page.PageInfo.Width / 2 + 150,   // upper‑right X
                page.PageInfo.Height / 2 + 50); // upper‑right Y

            // Create the watermark annotation. The annotation itself only exposes Opacity;
            // text and its appearance are set via SetTextAndState.
            WatermarkAnnotation watermark = new WatermarkAnnotation(page, rect)
            {
                Opacity = 1.0 // fully opaque; adjust if a translucent watermark is desired
            };

            // Set the watermark text and its visual style.
            watermark.SetTextAndState(
                new[] { "Confidential" },
                new TextState
                {
                    FontSize = 24,
                    ForegroundColor = Color.Blue
                });

            // Add the annotation to the page
            page.Annotations.Add(watermark);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
