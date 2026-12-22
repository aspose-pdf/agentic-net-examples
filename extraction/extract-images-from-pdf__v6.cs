// Extract Images from PDF with Indexed Filenames
//
// Loads a PDF using Aspose.Pdf, iterates through each page's image resources, and saves each image
// to disk with a sequential index prefixed to the filename.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            int imageCounter = 1; // Global counter to preserve original order across pages

            // Pages are 1‑based in Aspose.Pdf
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // Iterate over the XImage collection (not a dictionary)
                foreach (XImage img in page.Resources.Images)
                {
                    // Determine a file extension – fall back to .png if we cannot infer one
                    string ext = Path.GetExtension(img.Name ?? string.Empty);
                    if (string.IsNullOrEmpty(ext))
                        ext = ".png";

                    // Build a filename with the original index prefixed
                    string fileName = $"img_{imageCounter:D4}{ext}";
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the image to disk – XImage.Save expects a Stream, not a file path
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs);
                    }

                    Console.WriteLine($"Saved image {imageCounter} to '{outputPath}'");
                    imageCounter++;
                }
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
