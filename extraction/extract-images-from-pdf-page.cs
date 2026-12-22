// Extract Images from PDF Page and Save as JPEG
//
// Loads a PDF, extracts every image found on the second page, and saves each image as a JPEG file
// with sequential filenames.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based; page 2 is accessed with index 2
            if (pdfDoc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            Page pageTwo = pdfDoc.Pages[2];

            int imageIndex = 1;
            // Iterate over the image collection; it yields XImage objects directly
            foreach (XImage img in pageTwo.Resources.Images)
            {
                // Build a filename like "image_1.jpg", "image_2.jpg", etc.
                string outputPath = Path.Combine(outputFolder, $"image_{imageIndex}.jpg");

                // Save the image as JPEG using a FileStream and System.Drawing.Imaging.ImageFormat
                using (FileStream fs = File.Create(outputPath))
                {
                    img.Save(fs, ImageFormat.Jpeg);
                }

                Console.WriteLine($"Saved image {imageIndex} to '{outputPath}'");
                imageIndex++;
            }

            if (imageIndex == 1)
                Console.WriteLine("No images were found on page 2.");
        }
    }
}
