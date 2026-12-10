// Replace Image and Add Image Watermark to PDF
//
// Demonstrates how to replace a specific image in a PDF page and apply an image watermark with a
// fixed width using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class ReplaceAndWatermark
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";
        const string newImagePath = "newImg2.bmp";
        const string watermarkImagePath = "watermark.png";
        const string outputPdfPath = "replaceWatermark.pdf";

        if (!File.Exists(sourcePdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdfPath}");
            return;
        }
        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newImagePath}");
            return;
        }
        if (!File.Exists(watermarkImagePath))
        {
            Console.Error.WriteLine($"Watermark image not found: {watermarkImagePath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(sourcePdfPath))
        {
            // Work on the first page (pages are 1‑based in Aspose.Pdf).
            Page page = doc.Pages[1];

            // Replace the image at zero‑based index 2 (i.e., the third image in the collection).
            if (page.Resources.Images.Count > 2)
            {
                using (FileStream imgStream = File.OpenRead(newImagePath))
                {
                    // XImageCollection uses 1‑based indexing for Replace.
                    page.Resources.Images.Replace(3, imgStream);
                }
            }
            else
            {
                Console.WriteLine("The page does not contain an image at index 2; skipping replacement.");
            }

            // Create an ImageStamp for the watermark.
            ImageStamp watermark = new ImageStamp(watermarkImagePath)
            {
                // Set the desired width in points; height will scale proportionally.
                Width = 200,
                // Center the watermark on each page.
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                // Make the watermark semi‑transparent.
                Opacity = 0.3,
                // Place the watermark behind page content.
                Background = true
            };

            // Apply the watermark to every page.
            foreach (Page p in doc.Pages)
            {
                p.AddStamp(watermark);
            }

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved as '{outputPdfPath}'.");
    }
}
