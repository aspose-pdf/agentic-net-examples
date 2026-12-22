// Extract Images from Page Four and Generate a Manifest
//
// Loads a PDF, extracts all images from the fourth page, saves them as PNG files, and writes a text
// manifest that records the page number, image index, and file path.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "ExtractedImages";
        const string manifestPath = "manifest.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based; ensure page 4 exists
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            Page page = doc.Pages[4];
            int imageIndex = 0;

            // Create or overwrite the manifest file
            using (StreamWriter manifest = new StreamWriter(manifestPath, false))
            {
                // Iterate over images directly (XImageCollection is not a dictionary)
                foreach (XImage img in page.Resources.Images)
                {
                    imageIndex++;
                    string imageFile = Path.Combine(outputDir, $"page4_image_{imageIndex}.png");

                    // Save the image to disk – XImage.Save expects a Stream, not a file path
                    using (FileStream fs = new FileStream(imageFile, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs);
                    }

                    // Record page, index and file name in the manifest
                    manifest.WriteLine($"Page: 4, Index: {imageIndex}, File: {imageFile}");
                }
            }
        }

        Console.WriteLine("Image extraction completed. Manifest written to manifest.txt");
    }
}
