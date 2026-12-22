// Extract Images from PDF Page 5 and Generate Manifest
//
// The example loads a PDF with Aspose.Pdf, extracts all images from the fifth page, saves each as a
// JPEG file, and creates a text manifest listing the saved image filenames.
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
        const string inputPdfPath   = "input.pdf";
        const string outputFolder   = "ExtractedImages";
        const string manifestPath   = "manifest.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Verify that page 5 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            Page pageFive = doc.Pages[5];
            int imageIndex = 1;
            var manifestLines = new System.Collections.Generic.List<string>();

            // Iterate over the image collection; it yields XImage objects directly
            foreach (XImage img in pageFive.Resources.Images)
            {
                // Build a file name for each extracted image
                string imageFileName = $"page5_image_{imageIndex}.jpg";
                string imagePath     = Path.Combine(outputFolder, imageFileName);

                // Save the image as JPEG. XImage.Save expects a Stream, not a file path.
                using (FileStream fs = new FileStream(imagePath, FileMode.Create, FileAccess.Write))
                {
                    img.Save(fs, ImageFormat.Jpeg);
                }

                // Record the saved file in the manifest
                manifestLines.Add(imageFileName);
                imageIndex++;
            }

            // Write the manifest file (one file name per line)
            File.WriteAllLines(manifestPath, manifestLines);
        }

        Console.WriteLine("Image extraction complete. Manifest written to " + manifestPath);
    }
}
