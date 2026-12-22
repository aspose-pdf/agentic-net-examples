// Extract Images from PDF with Ordered Filenames
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through each page to extract embedded
// images, and saving each image to disk using a zero‑padded sequential filename.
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
        const string outputDir = "ExtractedImages";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            int imageIndex = 1; // extraction order counter

            // Aspose.Pdf uses 1‑based page indexing
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // Iterate over images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    // Determine a file extension – XImage does not expose format, default to png
                    string ext = GetExtension(img);

                    // Build filename with zero‑padded order number
                    string filePath = Path.Combine(outputDir, $"image_{imageIndex:D4}.{ext}");

                    // XImage.Save expects a Stream, not a file path
                    using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs);
                    }

                    Console.WriteLine($"Saved image #{imageIndex} to '{filePath}'");
                    imageIndex++;
                }
            }
        }
    }

    // Helper that returns a safe default extension for extracted images.
    // XImage in the core Aspose.Pdf API does not expose its original format, so we use PNG.
    private static string GetExtension(XImage img)
    {
        return "png";
    }
}
