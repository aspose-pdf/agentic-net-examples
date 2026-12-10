// Extract Images from PDF Pages
//
// Loads a PDF, iterates through each page's image resources, retrieves the raw bytes of each
// XImage, and saves them as separate image files.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                int imageCounter = 1;

                // Iterate over the images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    // Save the XImage to a memory stream to obtain the raw bytes
                    byte[] rawData;
                    using (var ms = new MemoryStream())
                    {
                        img.Save(ms); // XImage.Save accepts a Stream
                        rawData = ms.ToArray();
                    }

                    // Determine a file extension – default to PNG (most common and safe)
                    string extension = GetExtension(img);

                    // Build a unique file name per page and image
                    string fileName = $"page_{pageNum}_img_{imageCounter}{extension}";
                    string outPath  = Path.Combine(outputDir, fileName);

                    // Write the raw bytes to disk
                    File.WriteAllBytes(outPath, rawData);
                    Console.WriteLine($"Saved image: {outPath}");

                    imageCounter++;
                }
            }
        }
    }

    // Helper method – returns a safe default extension. The XImage class does not expose the original file name,
    // so we fall back to a generic PNG extension which works for the majority of extracted images.
    static string GetExtension(XImage img)
    {
        if (img == null)
            return ".bin"; // fallback for unexpected nulls
        return ".png";   // default safe extension
    }
}
