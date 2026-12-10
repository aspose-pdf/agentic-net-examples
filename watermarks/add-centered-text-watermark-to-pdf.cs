// Add Centered Text Watermark to All PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, create a centered semi‑transparent text stamp, apply it
// to every page, and save the watermarked document.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;   // TextStamp and related types

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "watermarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a centered text stamp (watermark)
            TextStamp watermark = new TextStamp("CONFIDENTIAL")
            {
                // Set appearance
                TextState = { FontSize = 72, FontStyle = FontStyles.Bold, ForegroundColor = Aspose.Pdf.Color.FromRgb(0.8, 0.0, 0.0) },
                Opacity = 0.3,                                   // semi‑transparent
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center,
                RotateAngle = 45                                 // optional diagonal rotation
            };

            // Apply the same stamp to every page (pages are 1‑based)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                page.AddStamp(watermark);
            }

            // Save the updated document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}