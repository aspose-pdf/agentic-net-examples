// Add Image Watermark to PDF Page
//
// Shows how to load a PDF, create an Image paragraph from a JPEG stream, add it to the first page,
// and save the watermarked document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "source.pdf";
        const string watermarkJpg = "watermark.jpg";
        const string outputPdf = "addedWatermark.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(watermarkJpg))
        {
            Console.Error.WriteLine($"Watermark image not found: {watermarkJpg}");
            return;
        }

        // Open the image stream first and keep it alive until the document is saved
        using (FileStream imgStream = new FileStream(watermarkJpg, FileMode.Open, FileAccess.Read))
        {
            // Load the source PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Aspose.Pdf uses 1‑based page indexing
                Page page = doc.Pages[1];

                // Create an Image paragraph and load the image via ImageStream
                Image watermark = new Image
                {
                    ImageStream = imgStream,
                    // Scale the watermark to cover the whole page (optional)
                    FixWidth = page.PageInfo.Width,
                    FixHeight = page.PageInfo.Height,
                    // Ensure the image is placed as a separate paragraph, not inline with text
                    IsInLineParagraph = false
                };

                // Add the image to the page's paragraph collection
                page.Paragraphs.Add(watermark);

                // Save the modified PDF
                doc.Save(outputPdf);
            }
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPdf}'.");
    }
}
