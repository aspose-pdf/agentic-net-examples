// Add FloatingBox Watermark to PDF Page
//
// Loads a PDF, creates a FloatingBox with a background image watermark, positions it 15 points from
// the left and bottom on page 4, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string watermarkPath = "watermark_small.png";

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(watermarkPath))
        {
            Console.Error.WriteLine($"Watermark image not found: {watermarkPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            Page page = doc.Pages[4];

            // Create a FloatingBox (width, height) and configure absolute positioning
            // Position it 15 points from the left and bottom of the page.
            // In absolute mode, Top is measured from the top of the page, so we calculate it
            // from the bottom by subtracting the desired bottom indent and the box height.
            float boxWidth = 200f;
            float boxHeight = 200f;
            float leftIndent = 15f;
            float bottomIndent = 15f;
            float topPosition = (float)(page.PageInfo.Height - bottomIndent - boxHeight); // cast from double to float

            // Load the watermark image via ImageStream (no path‑based ctor)
            using (FileStream imgStream = new FileStream(watermarkPath, FileMode.Open, FileAccess.Read))
            {
                Image watermarkImg = new Image { ImageStream = imgStream };

                FloatingBox floatingBox = new FloatingBox(boxWidth, boxHeight)
                {
                    PositioningMode = ParagraphPositioningMode.Absolute,
                    Left = leftIndent,
                    Top = topPosition,
                    BackgroundImage = watermarkImg
                };

                // Add the floating box to the page's content (paragraphs collection)
                page.Paragraphs.Add(floatingBox);

                // Save the modified PDF while the image stream is still open
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
