// Add Image Watermark as Background to PDF
//
// Shows how to load a PDF, create an ImageStamp set as a background watermark with opacity, add it
// to a page, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "watermarked.pdf";
        const string imagePath  = "watermark.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Watermark image not found: {imagePath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Select the page to which the watermark will be applied (first page in this example)
                Page page = doc.Pages[1];

                // Create an ImageStamp from the watermark image file
                ImageStamp stamp = new ImageStamp(imagePath)
                {
                    // Draw the stamp behind existing page content
                    Background = true,
                    // Set opacity to make the image appear as a watermark (0 = fully transparent, 1 = opaque)
                    Opacity = 0.2,
                    // Resize the stamp to cover the entire page
                    Width  = page.PageInfo.Width,
                    Height = page.PageInfo.Height,
                    // Position the stamp at the origin of the page (bottom‑left corner)
                    XIndent = 0,
                    YIndent = 0
                };

                // Add the stamp to the page
                page.AddStamp(stamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
