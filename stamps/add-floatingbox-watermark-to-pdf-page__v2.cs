// Add FloatingBox Watermark to PDF Page
//
// Loads a PDF, creates a FloatingBox with a background image as a watermark, positions it at
// specific X/Y indents on page 3, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for Rectangle if needed (core API)

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string watermarkPath = "watermark_large.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(watermarkPath))
        {
            Console.Error.WriteLine($"Watermark image not found: {watermarkPath}");
            return;
        }

        // Open the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("Document contains fewer than 3 pages.");
                return;
            }

            // Load the watermark image via a stream (Image has no ctor that takes a path)
            FileStream imgStream = new FileStream(watermarkPath, FileMode.Open, FileAccess.Read);
            Image watermarkImage = new Image { ImageStream = imgStream };

            // Create a FloatingBox paragraph element.
            // Width/Height are arbitrary – the image will fill the box.
            const float boxWidth = 200f;
            const float boxHeight = 200f;
            FloatingBox box = new FloatingBox(boxWidth, boxHeight)
            {
                BackgroundImage = watermarkImage,
                // Position the box absolutely: X‑indent = 30, Y‑indent = 40 from the bottom‑left corner.
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = 30f,
                // Top is measured from the top of the page, so we subtract the Y‑indent from page height.
                Top = doc.Pages[3].PageInfo.Height - 40f
            };

            // Add the FloatingBox to page 3
            Page page3 = doc.Pages[3];
            page3.Paragraphs.Add(box);

            // Save the modified PDF
            doc.Save(outputPath);

            // Dispose the image stream after the document is saved
            imgStream.Dispose();
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}
