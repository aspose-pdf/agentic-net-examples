// Extract Images from PDF and Save as PNG
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through its pages to extract embedded
// images, and saving each image as a PNG file.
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
        const string inputPath = "input.pdf";
        const string outputDir = "ExtractedImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            using (Document doc = new Document(inputPath))
            {
                int imageIndex = 1;
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    // Iterate directly over the XImage collection
                    foreach (XImage img in page.Resources.Images)
                    {
                        string outPath = Path.Combine(outputDir, $"Image_{imageIndex}.png");
                        // XImage.Save expects a Stream, not a file path
                        using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                        {
                            img.Save(fs, ImageFormat.Png);
                        }
                        Console.WriteLine($"Saved {outPath}");
                        imageIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
