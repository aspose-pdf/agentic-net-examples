// Extract First Image from Each PDF Page
//
// Loads a PDF document, iterates through its pages, extracts the first image found on each page,
// and saves it as a JPEG file in an output folder.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                bool saved = false;

                // Iterate the image collection; it yields XImage objects directly
                foreach (XImage img in page.Resources.Images)
                {
                    string outPath = Path.Combine(outputDir, $"Page_{i}_Image.jpg");
                    // XImage.Save expects a Stream, not a file path
                    using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs, ImageFormat.Jpeg);
                    }
                    Console.WriteLine($"Saved image from page {i} to {outPath}");
                    saved = true;
                    break; // Only the first image per page
                }

                if (!saved)
                {
                    Console.WriteLine($"No images found on page {i}");
                }
            }
        }
    }
}
