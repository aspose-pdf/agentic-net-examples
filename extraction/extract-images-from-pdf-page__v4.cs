// Extract Images from a Specific PDF Page
//
// Loads a PDF, accesses page 20, iterates over the images on that page, and saves each image to
// disk with filenames that include the page number.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based; page 20 is accessed via index 20
            if (doc.Pages.Count < 20)
            {
                Console.Error.WriteLine("The document has fewer than 20 pages.");
                return;
            }

            // Get the 20th page
            Page page = doc.Pages[20];

            // Iterate over each image found on the page via the core Resources.Images collection
            int imgIndex = 1;
            foreach (XImage img in page.Resources.Images)
            {
                // Build a filename that includes the page index (20) and image sequence number
                string fileName = $"page20_image_{imgIndex}.png";
                string outputPath = Path.Combine(outputDir, fileName);

                // Save the image to disk using a FileStream (XImage.Save expects a Stream)
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    img.Save(fs);
                }

                Console.WriteLine($"Saved image {imgIndex} to '{outputPath}'");
                imgIndex++;
            }

            if (imgIndex == 1)
            {
                Console.WriteLine("No images were found on page 20.");
            }
        }
    }
}
